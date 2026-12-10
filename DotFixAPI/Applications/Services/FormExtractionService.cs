using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using DotFixAPI.Applications.Configuracoes;
using DotFixAPI.DTOs;
using DotFixAPI.Interfaces;
using Microsoft.Extensions.Options;

namespace DotFixAPI.Applications.Services
{
	public class FormExtractionService : IFormExtractionService
	{
		private const string SchemaResposta = @"{
  ""campos"": {
    ""nomeCliente"": null,
    ""emailCliente"": null,
    ""telefoneCliente"": null,
    ""nomeServico"": null,
    ""descricao"": null,
    ""cep"": null,
    ""logradouro"": null,
    ""numero"": null,
    ""complemento"": null,
    ""bairro"": null,
    ""cidade"": null,
    ""estado"": null,
    ""dataAgendamento"": null
  },
  ""missingFields"": []
}";

		// Schema estruturado (responseSchema) aceito pelo Gemini
		private const string SchemaGemini = @"{
  ""type"": ""OBJECT"",
  ""properties"": {
    ""campos"": {
      ""type"": ""OBJECT"",
      ""properties"": {
        ""nomeCliente"": { ""type"": ""STRING"", ""nullable"": true },
        ""emailCliente"": { ""type"": ""STRING"", ""nullable"": true },
        ""telefoneCliente"": { ""type"": ""STRING"", ""nullable"": true },
        ""nomeServico"": { ""type"": ""STRING"", ""nullable"": true },
        ""descricao"": { ""type"": ""STRING"", ""nullable"": true },
        ""cep"": { ""type"": ""STRING"", ""nullable"": true },
        ""logradouro"": { ""type"": ""STRING"", ""nullable"": true },
        ""numero"": { ""type"": ""STRING"", ""nullable"": true },
        ""complemento"": { ""type"": ""STRING"", ""nullable"": true },
        ""bairro"": { ""type"": ""STRING"", ""nullable"": true },
        ""cidade"": { ""type"": ""STRING"", ""nullable"": true },
        ""estado"": { ""type"": ""STRING"", ""nullable"": true },
        ""dataAgendamento"": { ""type"": ""STRING"", ""nullable"": true }
      },
      ""required"": [
        ""nomeCliente"",
        ""emailCliente"",
        ""telefoneCliente"",
        ""nomeServico"",
        ""descricao"",
        ""cep"",
        ""logradouro"",
        ""numero"",
        ""complemento"",
        ""bairro"",
        ""cidade"",
        ""estado"",
        ""dataAgendamento""
      ]
    },
    ""missingFields"": {
      ""type"": ""ARRAY"",
      ""items"": { ""type"": ""STRING"" }
    }
  },
  ""required"": [""campos"", ""missingFields""]
}";

		// Campos obrigatórios para que o formulário de Agendamento possa ser enviado
		private static readonly string[] CamposObrigatorios =
		{
			"nomeCliente",
			"nomeServico",
			"cep",
			"logradouro",
			"bairro",
			"cidade",
			"estado",
			"dataAgendamento"
		};

		private static readonly JsonSerializerOptions JsonOptions = new()
		{
			PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
			PropertyNameCaseInsensitive = true,
			DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
		};

		private readonly HttpClient _httpClient;
		private readonly AiSettings _settings;
		private readonly ILogger<FormExtractionService> _logger;

		public FormExtractionService(HttpClient httpClient, IOptions<AiSettings> settings, ILogger<FormExtractionService> logger)
		{
			_httpClient = httpClient;
			_settings = settings.Value;
			_logger = logger;
		}

		public async Task<AutofillResponseDto> ExtrairAsync(AutofillRequestDto request, CancellationToken cancellationToken = default)
		{
			if (string.IsNullOrWhiteSpace(_settings.Endpoint) ||
				string.IsNullOrWhiteSpace(_settings.Model) ||
				string.IsNullOrWhiteSpace(_settings.ApiKey))
				throw new InvalidOperationException("Serviço de IA não configurado. Defina Endpoint, Model e ApiKey na seção 'Ai' da configuração.");

			var requisicao = new RequisicaoGemini
			{
				SystemInstruction = new ConteudoGemini
				{
					Parts = new List<ParteGemini> { new() { Text = MontarPromptSistema() } }
				},
				Contents = new List<ConteudoGemini>
				{
					new()
					{
						Role = "user",
						Parts = new List<ParteGemini> { new() { Text = MontarPromptUsuario(request) } }
					}
				},
				GenerationConfig = new ConfiguracaoGeracaoGemini
				{
					Temperature = 0.1m,
					ResponseMimeType = "application/json",
					ResponseSchema = JsonSerializer.Deserialize<JsonElement>(SchemaGemini)
				}
			};

			string corpoResposta;
			try
			{
				corpoResposta = await EnviarComRetentativasAsync(requisicao, cancellationToken);
			}
			catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
			{
				throw new TimeoutException("Tempo limite excedido ao consultar o serviço de IA.");
			}

			RespostaIa respostaIa = ExtrairRespostaIa(corpoResposta);
			if (respostaIa.Campos is null)
				throw new JsonException("Resposta do serviço de IA não contém 'campos'.");

			CamposAutofillDto campos = MesclarCampos(request.CurrentValues, respostaIa.Campos);
			List<string> missingFields = CalcularCamposFaltantes(campos, respostaIa.MissingFields);

			return new AutofillResponseDto
			{
				Campos = campos,
				MissingFields = missingFields,
				IsComplete = missingFields.Count == 0
			};
		}

		private static string MontarPromptSistema()
		{
			return $@"Você extrai dados de uma mensagem em texto livre para o formulário de agendamento de serviços de manutenção (DotFix).
Regras obrigatórias:
- Responda EXCLUSIVAMENTE com JSON válido, sem markdown, sem comentários e sem texto adicional.
- Nunca invente, deduza ou complete dados que não estejam explícitos na mensagem. Use null quando o campo não for identificado.
- Preserve os valores já informados em currentValues; não os substitua por null.
- O CEP deve conter apenas os 8 dígitos, sem hífen ou espaços.
- dataAgendamento deve usar o formato ISO 8601 (yyyy-MM-ddTHH:mm:ss) e somente quando data e hora estiverem explícitas; caso contrário, null.
- Preencha missingFields com os nomes em camelCase dos campos obrigatórios que não puderam ser identificados.
- Campos obrigatórios: {string.Join(", ", CamposObrigatorios)}.
Responda no seguinte schema JSON:
{SchemaResposta}";
		}

		private static string MontarPromptUsuario(AutofillRequestDto request)
		{
			string valoresAtuais = request.CurrentValues is null
				? "{}"
				: JsonSerializer.Serialize(request.CurrentValues, JsonOptions);

			return $@"Mensagem do cliente:
{request.Message}

Campos já preenchidos no formulário (currentValues):
{valoresAtuais}";
		}

		private static RespostaIa ExtrairRespostaIa(string corpoResposta)
		{
			using JsonDocument documento = JsonDocument.Parse(corpoResposta);
			string texto = ExtrairTextoGemini(documento.RootElement);
			string json = RemoverCercasMarkdown(texto);
			if (string.IsNullOrWhiteSpace(json))
				throw new JsonException("Resposta do serviço de IA vazia.");

			return JsonSerializer.Deserialize<RespostaIa>(json, JsonOptions)
				?? throw new JsonException("Não foi possível interpretar a resposta do serviço de IA.");
		}

		private static string ExtrairTextoGemini(JsonElement raiz)
		{
			if (raiz.TryGetProperty("promptFeedback", out JsonElement feedback) &&
				feedback.TryGetProperty("blockReason", out JsonElement blockReason))
				throw new JsonException($"Solicitação bloqueada pelo serviço de IA ({blockReason.GetString()}).");

			if (!raiz.TryGetProperty("candidates", out JsonElement candidates) ||
				candidates.ValueKind != JsonValueKind.Array ||
				candidates.GetArrayLength() == 0)
				throw new JsonException("Resposta do serviço de IA não contém 'candidates'.");

			if (!candidates[0].TryGetProperty("content", out JsonElement content) ||
				!content.TryGetProperty("parts", out JsonElement parts) ||
				parts.ValueKind != JsonValueKind.Array)
				throw new JsonException("Resposta do serviço de IA não contém 'content.parts'.");

			var textos = new List<string>();
			foreach (JsonElement parte in parts.EnumerateArray())
			{
				if (parte.TryGetProperty("text", out JsonElement texto) && texto.ValueKind == JsonValueKind.String)
					textos.Add(texto.GetString()!);
			}

			string resultado = string.Concat(textos);
			if (string.IsNullOrWhiteSpace(resultado))
				throw new JsonException("Resposta do serviço de IA vazia.");

			return resultado;
		}

		private string MontarUrl()
		{
			string endpoint = _settings.Endpoint.TrimEnd('/');
			return endpoint.Contains("{model}", StringComparison.Ordinal)
				? endpoint.Replace("{model}", _settings.Model, StringComparison.Ordinal)
				: $"{endpoint}/models/{_settings.Model}:generateContent";
		}

		private const int MaxTentativas = 3;

		// O Gemini devolve 429/5xx com frequência em horários de pico (ex.: "high demand"),
		// então tentamos novamente com espera crescente antes de desistir.
		private async Task<string> EnviarComRetentativasAsync(RequisicaoGemini requisicao, CancellationToken cancellationToken)
		{
			string corpo = JsonSerializer.Serialize(requisicao, JsonOptions);

			for (int tentativa = 1; ; tentativa++)
			{
				using var httpRequest = new HttpRequestMessage(HttpMethod.Post, MontarUrl());
				httpRequest.Headers.Add("x-goog-api-key", _settings.ApiKey);
				httpRequest.Content = new StringContent(corpo, Encoding.UTF8, "application/json");

				using HttpResponseMessage httpResponse = await _httpClient.SendAsync(httpRequest, HttpCompletionOption.ResponseHeadersRead, cancellationToken);

				if (httpResponse.IsSuccessStatusCode)
					return await httpResponse.Content.ReadAsStringAsync(cancellationToken);

				int status = (int)httpResponse.StatusCode;
				string corpoErro = await httpResponse.Content.ReadAsStringAsync(cancellationToken);
				_logger.LogWarning(
					"Serviço de IA respondeu {Status} (tentativa {Tentativa}/{Max}). Corpo: {Corpo}",
					status,
					tentativa,
					MaxTentativas,
					corpoErro.Length > 2000 ? corpoErro[..2000] : corpoErro);

				if (tentativa >= MaxTentativas || !ErroTransitorio(status))
					throw new HttpRequestException(DescreverFalha(status));

				await Task.Delay(TimeSpan.FromMilliseconds(500 * tentativa), cancellationToken);
			}
		}

		private static bool ErroTransitorio(int status)
			=> status == 408 || status == 429 || status >= 500;

		private static string DescreverFalha(int status)
			=> status == 429 || status >= 500
				? $"O serviço de IA está temporariamente sobrecarregado (HTTP {status}). Tente novamente em instantes."
				: $"O serviço de IA recusou a requisição (HTTP {status}). Verifique a configuração da chave de API.";

		private static string RemoverCercasMarkdown(string texto)
		{
			texto = texto.Trim();
			if (!texto.StartsWith("```"))
				return texto;

			int primeiraQuebra = texto.IndexOf('\n');
			if (primeiraQuebra >= 0)
				texto = texto[(primeiraQuebra + 1)..];

			if (texto.EndsWith("```"))
				texto = texto[..^3];

			return texto.Trim();
		}

		private static CamposAutofillDto MesclarCampos(CamposAutofillDto? atuais, CamposAutofillDto extraidos)
		{
			return new CamposAutofillDto
			{
				NomeCliente = Escolher(atuais?.NomeCliente, extraidos.NomeCliente),
				EmailCliente = Escolher(atuais?.EmailCliente, extraidos.EmailCliente),
				TelefoneCliente = Escolher(atuais?.TelefoneCliente, extraidos.TelefoneCliente),
				NomeServico = Escolher(atuais?.NomeServico, extraidos.NomeServico),
				Descricao = Escolher(atuais?.Descricao, extraidos.Descricao),
				CEP = Escolher(atuais?.CEP, extraidos.CEP),
				Logradouro = Escolher(atuais?.Logradouro, extraidos.Logradouro),
				Numero = Escolher(atuais?.Numero, extraidos.Numero),
				Complemento = Escolher(atuais?.Complemento, extraidos.Complemento),
				Bairro = Escolher(atuais?.Bairro, extraidos.Bairro),
				Cidade = Escolher(atuais?.Cidade, extraidos.Cidade),
				Estado = Escolher(atuais?.Estado, extraidos.Estado),
				DataAgendamento = Escolher(atuais?.DataAgendamento, extraidos.DataAgendamento)
			};
		}

		private static string? Escolher(string? valorAtual, string? valorExtraido)
			=> string.IsNullOrWhiteSpace(valorAtual) ? valorExtraido : valorAtual;

		private static List<string> CalcularCamposFaltantes(CamposAutofillDto campos, List<string>? faltantesIa)
		{
			var mapa = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase)
			{
				["nomeCliente"] = campos.NomeCliente,
				["nomeServico"] = campos.NomeServico,
				["cep"] = campos.CEP,
				["logradouro"] = campos.Logradouro,
				["bairro"] = campos.Bairro,
				["cidade"] = campos.Cidade,
				["estado"] = campos.Estado,
				["dataAgendamento"] = campos.DataAgendamento
			};

			var faltantes = new List<string>();

			// Considera o que a IA sinalizou, mas normaliza e valida contra os valores finais
			if (faltantesIa is not null)
			{
				foreach (string nome in faltantesIa)
				{
					string? campo = CamposObrigatorios.FirstOrDefault(c =>
						string.Equals(c, nome?.Trim(), StringComparison.OrdinalIgnoreCase));

					if (campo is not null && string.IsNullOrWhiteSpace(mapa[campo]) && !faltantes.Contains(campo))
						faltantes.Add(campo);
				}
			}

			// Garante que todo campo obrigatório ainda vazio seja reportado
			foreach (string campo in CamposObrigatorios)
			{
				if (string.IsNullOrWhiteSpace(mapa[campo]) && !faltantes.Contains(campo))
					faltantes.Add(campo);
			}

			return faltantes;
		}

		private sealed class RequisicaoGemini
		{
			[JsonPropertyName("systemInstruction")]
			public ConteudoGemini SystemInstruction { get; set; } = new();

			[JsonPropertyName("contents")]
			public List<ConteudoGemini> Contents { get; set; } = new();

			[JsonPropertyName("generationConfig")]
			public ConfiguracaoGeracaoGemini GenerationConfig { get; set; } = new();
		}

		private sealed class ConteudoGemini
		{
			[JsonPropertyName("role")]
			public string? Role { get; set; }

			[JsonPropertyName("parts")]
			public List<ParteGemini> Parts { get; set; } = new();
		}

		private sealed class ParteGemini
		{
			[JsonPropertyName("text")]
			public string Text { get; set; } = null!;
		}

		private sealed class ConfiguracaoGeracaoGemini
		{
			[JsonPropertyName("temperature")]
			public decimal Temperature { get; set; }

			[JsonPropertyName("responseMimeType")]
			public string ResponseMimeType { get; set; } = "application/json";

			[JsonPropertyName("responseSchema")]
			public JsonElement ResponseSchema { get; set; }
		}

		private sealed class RespostaIa
		{
			[JsonPropertyName("campos")]
			public CamposAutofillDto? Campos { get; set; }

			[JsonPropertyName("missingFields")]
			public List<string>? MissingFields { get; set; }
		}
	}
}
