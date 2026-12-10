using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace DotFixAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class GeminiController : ControllerBase
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;

    public GeminiController(IHttpClientFactory httpClientFactory, IConfiguration configuration)
    {
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
    }

    [HttpPost("gerar")]
    public async Task<IActionResult> Gerar([FromBody] GeminiRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Prompt))
            return BadRequest(new { mensagem = "O campo prompt é obrigatório." });
        if (request.Prompt.Length > 30000)
            return BadRequest(new { mensagem = "O prompt excede o limite de 30.000 caracteres." });

        var apiKey = _configuration["Ai:ApiKey"];
        if (string.IsNullOrWhiteSpace(apiKey))
            return StatusCode(503, new { mensagem = "A integração Gemini não está configurada. Defina Ai__ApiKey no ambiente." });

        var model = _configuration["Ai:Model"];
        if (string.IsNullOrWhiteSpace(model)) model = "gemini-3.5-flash-lite";

        var url = $"https://generativelanguage.googleapis.com/v1beta/models/{Uri.EscapeDataString(model)}:generateContent";
        using var message = new HttpRequestMessage(HttpMethod.Post, url);
        message.Headers.TryAddWithoutValidation("x-goog-api-key", apiKey);
        message.Content = JsonContent.Create(new
        {
            contents = new[] { new { parts = new[] { new { text = request.Prompt } } } }
        });

        try
        {
            using var response = await _httpClientFactory.CreateClient().SendAsync(message, cancellationToken);
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                return StatusCode((int)response.StatusCode, new
                {
                    mensagem = "O Gemini recusou a solicitação.",
                    statusGemini = (int)response.StatusCode,
                    detalhe = Truncar(body)
                });
            }

            return Content(body, "application/json");
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (HttpRequestException)
        {
            return StatusCode(502, new { mensagem = "Não foi possível conectar à API Gemini." });
        }
    }

    [HttpPost("/api/Agendamento/autofill")]
    public async Task<IActionResult> Autofill([FromBody] AutofillRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Message))
            return BadRequest(new { mensagem = "O campo message é obrigatório." });
        if (request.Message.Length > 12000)
            return BadRequest(new { mensagem = "A mensagem excede o limite permitido." });

        var prompt = $$"""
            Extraia somente os dados de agendamento presentes na mensagem abaixo. Não invente valores.
            Retorne apenas um objeto JSON válido, sem markdown, com a estrutura exata:
            {"campos":{"nomeCliente":null,"emailCliente":null,"telefoneCliente":null,"nomeServico":null,"descricao":null,"cep":null,"logradouro":null,"numero":null,"complemento":null,"bairro":null,"cidade":null,"estado":null,"dataAgendamento":null},"missingFields":[],"isComplete":false}
            `missingFields` deve listar os nomes dos campos obrigatórios ausentes entre nomeCliente,emailCliente,telefoneCliente,nomeServico,cep,logradouro,bairro,cidade,estado,dataAgendamento. `isComplete` deve ser true somente se todos esses campos estiverem disponíveis. Datas devem ficar em ISO 8601 quando possível. Use os valores atuais apenas como contexto e não os altere sem instrução explícita.
            Valores atuais: {{JsonSerializer.Serialize(request.CurrentValues)}}
            Mensagem do usuário: {{request.Message}}
            """;

        var apiKey = _configuration["Ai:ApiKey"];
        if (string.IsNullOrWhiteSpace(apiKey))
            return StatusCode(503, new { mensagem = "A integração Gemini não está configurada. Defina Ai__ApiKey no ambiente." });

        var model = _configuration["Ai:Model"];
        if (string.IsNullOrWhiteSpace(model)) model = "gemini-3.5-flash-lite";
        var url = $"https://generativelanguage.googleapis.com/v1beta/models/{Uri.EscapeDataString(model)}:generateContent";

        using var message = new HttpRequestMessage(HttpMethod.Post, url);
        message.Headers.TryAddWithoutValidation("x-goog-api-key", apiKey);
        message.Content = JsonContent.Create(new
        {
            contents = new[] { new { parts = new[] { new { text = prompt } } } },
            generationConfig = new { responseMimeType = "application/json", temperature = 0.1 }
        });

        try
        {
            using var response = await _httpClientFactory.CreateClient().SendAsync(message, cancellationToken);
            var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);
            if (!response.IsSuccessStatusCode)
                return StatusCode((int)response.StatusCode, new { mensagem = "O Gemini recusou a solicitação.", statusGemini = (int)response.StatusCode, detalhe = Truncar(responseBody) });

            using var geminiResult = JsonDocument.Parse(responseBody);
            var text = geminiResult.RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text").GetString();
            if (string.IsNullOrWhiteSpace(text))
                return StatusCode(502, new { mensagem = "O Gemini não retornou dados para preencher o formulário." });

            using var autofillResult = JsonDocument.Parse(text);
            return Content(autofillResult.RootElement.GetRawText(), "application/json");
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (HttpRequestException)
        {
            return StatusCode(502, new { mensagem = "Não foi possível conectar à API Gemini." });
        }
        catch (JsonException)
        {
            return StatusCode(502, new { mensagem = "O Gemini retornou uma resposta inválida para o preenchimento." });
        }
    }

    private static string Truncar(string value) => value.Length <= 1500 ? value : value[..1500];

    public sealed class GeminiRequest
    {
        public string Prompt { get; set; } = string.Empty;
    }

    public sealed class AutofillRequest
    {
        public string Message { get; set; } = string.Empty;
        public JsonElement? CurrentValues { get; set; }
    }
}
