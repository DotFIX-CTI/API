using DotFixAPI.Applications.Conversao;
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

        // GET
        [HttpGet]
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

        // GET - ID
        [HttpGet("{id:int}")]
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

        // GET - Imagem por ID
        [HttpGet("imagem/{id:int}")]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public async Task<IActionResult> ObterImagem(int id, CancellationToken cancellationToken = default)
        {
            try
            {
                byte[]? bytes = await _service.ObterImagemAsync(id, cancellationToken);
                if (bytes == null || bytes.Length == 0)
                    return NoContent();

                string contentType = ImagemByte.ObterMimeType(bytes);
                return File(bytes, contentType);
            }
            catch (DomainException)
            {
                return NoContent();
            }
            catch (Exception)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao buscar imagem da equipe." });
            }
        }

        // POST
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<LerEquipeDto>> Adicionar(
            [FromForm] CriarEquipeDto equipeDto,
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

        // PUT
        [HttpPut("{id:int}")]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<LerEquipeDto>> Atualizar(
            int id,
            [FromForm] AtualizarEquipeDto dto,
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

        // DELETE
        [HttpDelete("{id:int}")]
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