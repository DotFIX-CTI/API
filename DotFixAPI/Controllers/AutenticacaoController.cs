using DotFixAPI.Applications.Services;
using DotFixAPI.DTOs;
using DotFixAPI.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using System.Text.Json;

namespace DotFixAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AutenticacaoController : ControllerBase
    {
        private readonly AutenticacaoService _service;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public AutenticacaoController(AutenticacaoService service, IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _service = service;
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        [HttpPost("login")]
        public async Task<ActionResult<TokenDto>> Login(AutenticacaoDto loginDto, CancellationToken cancellationToken)
        {
            try
            {
                var token = await _service.LoginAsync(loginDto, cancellationToken);
                return Ok(token);
            }
            catch (DomainException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao realizar autenticação." });
            }
        }

        [HttpPost("google")]
        public async Task<ActionResult<TokenDto>> LoginComGoogle(GoogleLoginDto loginDto, CancellationToken cancellationToken)
        {
            try
            {
                var token = await _service.LoginComGoogleAsync(loginDto, cancellationToken);
                return Ok(token);
            }
            catch (DomainException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao realizar autenticação com Google." });
            }
        }

        [HttpPost("recuperar-senha")]
        [HttpPost("esqueci-senha")]
        public async Task<IActionResult> RecuperarSenha([FromBody] RecuperarSenhaRequest request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Email))
                return BadRequest(new { mensagem = "Informe um e-mail válido." });

            var supabaseUrl = _configuration["Supabase:Url"]?.TrimEnd('/');
            var anonKey = _configuration["Supabase:AnonKey"];
            if (string.IsNullOrWhiteSpace(supabaseUrl) || string.IsNullOrWhiteSpace(anonKey))
                return StatusCode(503, new { mensagem = "Recuperação de senha não configurada. Defina Supabase__Url e Supabase__AnonKey no Render." });

            if (!Uri.TryCreate(supabaseUrl, UriKind.Absolute, out var baseUri) ||
                (baseUri.Scheme != Uri.UriSchemeHttps && !baseUri.IsLoopback))
                return StatusCode(503, new { mensagem = "Supabase__Url deve ser uma URL HTTPS válida." });

            var redirectTo = _configuration["Supabase:PasswordResetRedirectUrl"];
            var endpoint = $"{supabaseUrl}/auth/v1/recover";
            if (!string.IsNullOrWhiteSpace(redirectTo))
                endpoint += $"?redirect_to={Uri.EscapeDataString(redirectTo)}";

            using var message = new HttpRequestMessage(HttpMethod.Post, endpoint);
            message.Headers.TryAddWithoutValidation("apikey", anonKey);
            message.Content = JsonContent.Create(new { email = request.Email.Trim() });

            try
            {
                using var response = await _httpClientFactory.CreateClient().SendAsync(message, cancellationToken);
                if (response.IsSuccessStatusCode)
                    return Ok(new { mensagem = "Se o e-mail estiver cadastrado, você receberá instruções para redefinir a senha." });

                var detail = await response.Content.ReadAsStringAsync(cancellationToken);
                return StatusCode((int)response.StatusCode, new
                {
                    mensagem = "O Supabase não conseguiu iniciar a recuperação de senha.",
                    detalhe = detail.Length <= 1000 ? detail : detail[..1000]
                });
            }
            catch (HttpRequestException)
            {
                return StatusCode(502, new { mensagem = "Não foi possível conectar ao Supabase Auth." });
            }
        }

        [HttpPost("redefinir-senha")]
        public async Task<IActionResult> RedefinirSenha([FromBody] RedefinirSenhaRequest request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Codigo) ||
                string.IsNullOrWhiteSpace(request.NovaSenha))
                return BadRequest(new { mensagem = "E-mail, código de recuperação e nova senha são obrigatórios." });
            if (request.NovaSenha.Length < 6 || request.NovaSenha.Length > 32)
                return BadRequest(new { mensagem = "A senha deve ter entre 6 e 32 caracteres." });

            var supabaseUrl = _configuration["Supabase:Url"]?.TrimEnd('/');
            var anonKey = _configuration["Supabase:AnonKey"];
            if (string.IsNullOrWhiteSpace(supabaseUrl) || string.IsNullOrWhiteSpace(anonKey))
                return StatusCode(503, new { mensagem = "Recuperação de senha não configurada no servidor." });

            try
            {
                var client = _httpClientFactory.CreateClient();
                using var verifyRequest = new HttpRequestMessage(HttpMethod.Post, $"{supabaseUrl}/auth/v1/verify");
                verifyRequest.Headers.TryAddWithoutValidation("apikey", anonKey);
                verifyRequest.Content = JsonContent.Create(new
                {
                    type = "recovery",
                    email = request.Email.Trim(),
                    token = request.Codigo.Trim()
                });

                using var verifyResponse = await client.SendAsync(verifyRequest, cancellationToken);
                if (!verifyResponse.IsSuccessStatusCode)
                    return BadRequest(new { mensagem = "Código inválido ou expirado. Solicite um novo código." });

                using var authResult = await JsonDocument.ParseAsync(
                    await verifyResponse.Content.ReadAsStreamAsync(cancellationToken), cancellationToken: cancellationToken);
                if (!authResult.RootElement.TryGetProperty("access_token", out var accessTokenElement) ||
                    string.IsNullOrWhiteSpace(accessTokenElement.GetString()))
                    return StatusCode(502, new { mensagem = "Supabase não retornou a sessão necessária para redefinir a senha." });

                using var updateRequest = new HttpRequestMessage(HttpMethod.Put, $"{supabaseUrl}/auth/v1/user");
                updateRequest.Headers.TryAddWithoutValidation("apikey", anonKey);
                updateRequest.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue(
                    "Bearer", accessTokenElement.GetString());
                updateRequest.Content = JsonContent.Create(new { password = request.NovaSenha });

                using var updateResponse = await client.SendAsync(updateRequest, cancellationToken);
                if (!updateResponse.IsSuccessStatusCode)
                    return StatusCode((int)updateResponse.StatusCode, new { mensagem = "O Supabase não conseguiu atualizar a senha." });

                return Ok(new { mensagem = "Senha redefinida com sucesso. Faça login com a nova senha." });
            }
            catch (HttpRequestException)
            {
                return StatusCode(502, new { mensagem = "Não foi possível conectar ao Supabase Auth." });
            }
            catch (JsonException)
            {
                return StatusCode(502, new { mensagem = "O Supabase retornou uma resposta inválida." });
            }
        }

        public sealed class RecuperarSenhaRequest
        {
            public string Email { get; set; } = string.Empty;
        }

        public sealed class RedefinirSenhaRequest
        {
            public string Email { get; set; } = string.Empty;
            public string Codigo { get; set; } = string.Empty;
            public string NovaSenha { get; set; } = string.Empty;
        }
    }
}
