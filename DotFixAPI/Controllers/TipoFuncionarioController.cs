using DotFixAPI.Domains;
using DotFixAPI.DTOs;
using DotFixAPI.Exceptions;
using DotFixAPI.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DotFixAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TipoFuncionarioController : ControllerBase
    {
        private readonly ITipoFuncionarioRepository _repository;

        public TipoFuncionarioController(ITipoFuncionarioRepository repository)
        {
            _repository = repository;
        }

        [HttpGet] // GET
        public async Task<ActionResult<List<TipoFuncionarioDto>>> Listar(CancellationToken cancellationToken = default)
        {
            try
            {
                List<TipoFuncionario> tipos = await _repository.ListarAsync(cancellationToken);

                List<TipoFuncionarioDto> resultado = tipos
                    .Select(t => new TipoFuncionarioDto
                    {
                        TipoFuncionarioID = t.TipoFuncionarioID,
                        NomeTipo = t.NomeTipo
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
                return StatusCode(500, new { mensagem = "Erro interno ao listar tipos de funcionário." });
            }
        }
    }
}