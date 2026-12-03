using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using DotFixAPI.Applications.Configuracoes;
using DotFixAPI.Interfaces;
using Microsoft.Extensions.Options;

namespace DotFixAPI.Applications.Services
{
	public class MailjetEmailService : IEmailService
	{
		private readonly HttpClient _httpClient;
		private readonly MailjetSettings _settings;
		private readonly ILogger<MailjetEmailService> _logger;

		public MailjetEmailService(HttpClient httpClient, IOptions<MailjetSettings> settings, ILogger<MailjetEmailService> logger)
		{
			_httpClient = httpClient;
			_settings = settings.Value;
			_logger = logger;
		}

		public async Task EnviarCodigoRecuperacaoAsync(string nomeDestinatario, string emailDestinatario, string codigo, CancellationToken cancellationToken = default)
		{
			if (string.IsNullOrWhiteSpace(_settings.ApiKey) ||
				string.IsNullOrWhiteSpace(_settings.ApiSecret) ||
				string.IsNullOrWhiteSpace(_settings.RemetenteEmail))
				throw new InvalidOperationException("Serviço de e-mail não configurado. Defina ApiKey, ApiSecret e RemetenteEmail na seção 'Mailjet' da configuração.");

			var mensagem = new
			{
				Messages = new[]
				{
					new
					{
						From = new
						{
							Email = _settings.RemetenteEmail,
							Name = _settings.RemetenteNome
						},
						To = new[]
						{
							new
							{
								Email = emailDestinatario,
								Name = nomeDestinatario
							}
						},
						Subject = "DotFix - Código de recuperação de senha",
						TextPart = $"Olá, {nomeDestinatario}!\n\nSeu código de recuperação de senha é: {codigo}\n\nO código expira em 15 minutos. Se você não solicitou a troca de senha, ignore este e-mail.",
						HTMLPart = $@"<h3>Recuperação de senha - DotFix</h3>
<p>Olá, {nomeDestinatario}!</p>
<p>Seu código de recuperação de senha é:</p>
<p style=""font-size:28px;font-weight:bold;letter-spacing:6px;"">{codigo}</p>
<p>O código expira em <strong>15 minutos</strong>. Se você não solicitou a troca de senha, ignore este e-mail.</p>"
					}
				}
			};

			using var request = new HttpRequestMessage(HttpMethod.Post, $"{_settings.BaseUrl.TrimEnd('/')}/send");

			string credenciais = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{_settings.ApiKey}:{_settings.ApiSecret}"));
			request.Headers.Authorization = new AuthenticationHeaderValue("Basic", credenciais);

			request.Content = new StringContent(
				JsonSerializer.Serialize(mensagem),
				Encoding.UTF8,
				"application/json");

			using HttpResponseMessage response = await _httpClient.SendAsync(request, cancellationToken);
			if (!response.IsSuccessStatusCode)
			{
				string corpoErro = await response.Content.ReadAsStringAsync(cancellationToken);
				_logger.LogWarning(
					"Mailjet respondeu {Status} ao enviar código de recuperação. Corpo: {Corpo}",
					(int)response.StatusCode,
					corpoErro.Length > 2000 ? corpoErro[..2000] : corpoErro);

				throw new HttpRequestException("Não foi possível enviar o e-mail de recuperação de senha.");
			}
		}
	}
}
