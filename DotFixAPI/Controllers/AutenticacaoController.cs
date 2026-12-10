using DotFixAPI.Applications.Services;
using DotFixAPI.DTOs;
using DotFixAPI.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DotFixAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AutenticacaoController : ControllerBase
    {
        private readonly AutenticacaoService _service;
        private readonly RecuperacaoSenhaService _recuperacaoService;

        public AutenticacaoController(AutenticacaoService service, RecuperacaoSenhaService recuperacaoService)
        {
            _service = service;
            _recuperacaoService = recuperacaoService;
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

        // POST - solicita o envio do código de recuperação por e-mail
        [HttpPost("esqueci-senha")]
        public async Task<IActionResult> EsqueciSenha(EsqueciSenhaDto dto, CancellationToken cancellationToken)
        {
            try
            {
                await _recuperacaoService.SolicitarCodigoAsync(dto, cancellationToken);
                return Ok(new { mensagem = "Se o e-mail estiver cadastrado, um código de recuperação foi enviado." });
            }
            catch (DomainException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao solicitar recuperação de senha." });
            }
        }

        // POST - valida o código recebido e redefine a senha
        [HttpPost("redefinir-senha")]
        public async Task<IActionResult> RedefinirSenha(RedefinirSenhaDto dto, CancellationToken cancellationToken)
        {
            try
            {
                await _recuperacaoService.RedefinirSenhaAsync(dto, cancellationToken);
                return Ok(new { mensagem = "Senha redefinida com sucesso." });
            }
            catch (DomainException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao redefinir senha." });
            }
        }
    }
}
