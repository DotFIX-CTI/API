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

        public AutenticacaoController(AutenticacaoService service)
        {
            _service = service;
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
    }
}
