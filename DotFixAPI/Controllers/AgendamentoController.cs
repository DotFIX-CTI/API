using DotFixAPI.Applications.Services;
using DotFixAPI.DTOs;
using DotFixAPI.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace DotFixAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AgendamentoController : ControllerBase
    {
        private readonly AgendamentoService _service;

        public AgendamentoController(AgendamentoService service)
        {
            _service = service;
        }

        [HttpGet] // GET
        public async Task<ActionResult<List<LerAgendamentoDto>>> Listar(CancellationToken cancellationToken = default)
        {
            try
            {
                List<LerAgendamentoDto> agendamentos = await _service.ListarAsync(cancellationToken);
                return Ok(agendamentos);
            }
            catch (DomainException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao listar agendamentos." });
            }
        }
    }
}