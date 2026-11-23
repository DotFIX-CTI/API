using DotFixAPI.Applications.Services;
using DotFixAPI.DTOs;
using DotFixAPI.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace DotFixAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EquipeController : ControllerBase
    {
        private readonly EquipeService _service;

        public EquipeController(EquipeService service)
        {
            _service = service;
        }

        [HttpGet] // GET
        public async Task<ActionResult<List<LerEquipeDto>>> Listar(CancellationToken cancellationToken = default)
        {
            try
            {
                List<LerEquipeDto> equipes = await _service.ListarAsync(cancellationToken);
                return Ok(equipes);
            }
            catch (DomainException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao listar equipes." });
            }
        }

        [HttpGet("{id:int}")] // GET - ID
        public async Task<ActionResult<LerEquipeDto>> ObterPorId(int id, CancellationToken cancellationToken = default)
        {
            try
            {
                LerEquipeDto equipe = await _service.ObterPorIdAsync(id, cancellationToken);
                return Ok(equipe);
            }
            catch (DomainException ex)
            {
                return NotFound(new { mensagem = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao buscar equipe." });
            }
        }

        [HttpPost] // POST
        public async Task<ActionResult<LerEquipeDto>> Adicionar(
            [FromBody] CriarEquipeDto equipeDto,
            CancellationToken cancellationToken = default)
        {
            try
            {
                LerEquipeDto equipeCriada = await _service.AdicionarAsync(equipeDto, cancellationToken);
                return CreatedAtAction(nameof(ObterPorId), new { id = equipeCriada.EquipeID }, equipeCriada);
            }
            catch (DomainException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao cadastrar equipe." });
            }
        }

        [HttpPut("{id:int}")] // PUT
        public async Task<ActionResult<LerEquipeDto>> Atualizar(
            int id,
            [FromBody] AtualizarEquipeDto dto,
            CancellationToken cancellationToken = default)
        {
            try
            {
                LerEquipeDto equipeAtualizada = await _service.AtualizarAsync(id, dto, cancellationToken);
                return Ok(equipeAtualizada);
            }
            catch (DomainException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao atualizar equipe." });
            }
        }

        [HttpDelete("{id:int}")] // DELETE
        public async Task<IActionResult> Deletar(int id, CancellationToken cancellationToken = default)
        {
            try
            {
                await _service.DeletarAsync(id, cancellationToken);
                return NoContent();
            }
            catch (DomainException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao excluir equipe." });
            }
        }
    }
}