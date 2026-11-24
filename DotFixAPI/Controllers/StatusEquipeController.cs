using DotFixAPI.Domains;
using DotFixAPI.DTOs;
using DotFixAPI.Exceptions;
using DotFixAPI.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DotFixAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StatusEquipeController : ControllerBase
    {
        private readonly IStatusEquipeRepository _repository;

        public StatusEquipeController(IStatusEquipeRepository repository)
        {
            _repository = repository;
        }

        [HttpGet] // GET
        public async Task<ActionResult<List<StatusEquipeDto>>> Listar(CancellationToken cancellationToken = default)
        {
            try
            {
                List<StatusEquipe> statusList = await _repository.ListarAsync(cancellationToken);

                List<StatusEquipeDto> resultado = statusList
                    .Select(s => new StatusEquipeDto
                    {
                        StatusEquipeID = s.StatusEquipeID,
                        NomeStatus = s.NomeStatus
                    })
                    .ToList();

                return Ok(resultado);
            }
            catch (DomainException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao listar status da equipe." });
            }
        }
    }
}