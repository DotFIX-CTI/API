using DotFixAPI.Domains;
using DotFixAPI.DTOs;
using DotFixAPI.Exceptions;
using DotFixAPI.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DotFixAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StatusAgendamentoController : ControllerBase
    {
        private readonly IStatusAgendamentoRepository _repository;

        public StatusAgendamentoController(IStatusAgendamentoRepository repository)
        { 
            _repository = repository;
        }

        [HttpGet] // GET
        public async Task<ActionResult<List<StatusAgendamentoDto>>> Listar(CancellationToken cancellationToken = default)
        {
            try
            {
                var lista = await _repository.ListarAsync(cancellationToken);

                var resultado = lista.Select(s => new StatusAgendamentoDto
                {
                    StatusAgendamentoID = s.StatusAgendamentoID,
                    NomeStatus = s.NomeStatus
                }).ToList();

                return Ok(resultado);
            }
            catch (DomainException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao listar status de agendamento." });
            }
        }
    }
}
