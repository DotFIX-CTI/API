using DotFixAPI.Applications.Services;
using DotFixAPI.DTOs;
using DotFixAPI.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace DotFixAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FuncionarioController : ControllerBase
    {
        private readonly FuncionarioService _service;

        public FuncionarioController(FuncionarioService service)
        {
            _service = service;
        }

        [HttpGet] // GET
        public async Task<ActionResult<List<LerFuncionarioDto>>> Listar(CancellationToken cancellationToken = default)
        {
            List<LerFuncionarioDto> lista = await _service.ListarAsync(cancellationToken);
            return Ok(lista);
        }

        [HttpGet("{id:int}")] // GET - ID
        public async Task<ActionResult<LerFuncionarioDto>> ObterPorId(int id, CancellationToken cancellationToken = default)
        {
            try
            {
                LerFuncionarioDto funcionario = await _service.ObterPorIdAsync(id, cancellationToken);
                return Ok(funcionario);
            }
            catch (DomainException ex)
            {
                return NotFound(new { mensagem = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao buscar funcionário." });
            }
        }

        [HttpGet("{id:int}/imagem")] // GET - Imagem por ID
        [HttpGet("imagem/{id:int}")]
        [ResponseCache(Duration = 3600, Location = ResponseCacheLocation.Client)]
        public async Task<IActionResult> ObterImagem(int id, CancellationToken cancellationToken = default)
        {
            try
            {
                byte[] bytes = await _service.ObterImagemAsync(id, cancellationToken);
                string contentType = ObterMimeType(bytes);
                return File(bytes, contentType);
            }
            catch (DomainException ex)
            {
                return NotFound(new { mensagem = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao buscar imagem do funcionário." });
            }
        }

        private static string ObterMimeType(byte[] bytes)
        {
            if (bytes == null || bytes.Length < 4)
                return "application/octet-stream";

            // JPEG: FF D8 FF
            if (bytes[0] == 0xFF && bytes[1] == 0xD8 && bytes[2] == 0xFF)
                return "image/jpeg";

            // PNG: 89 50 4E 47
            if (bytes[0] == 0x89 && bytes[1] == 0x50 && bytes[2] == 0x4E && bytes[3] == 0x47)
                return "image/png";

            // GIF: 47 49 46 38
            if (bytes[0] == 0x47 && bytes[1] == 0x49 && bytes[2] == 0x46 && bytes[3] == 0x38)
                return "image/gif";

            // WebP: RIFF .... WEBP
            if (bytes.Length >= 12 &&
                bytes[0] == 0x52 && bytes[1] == 0x49 && bytes[2] == 0x46 && bytes[3] == 0x46 &&
                bytes[8] == 0x57 && bytes[9] == 0x45 && bytes[10] == 0x42 && bytes[11] == 0x50)
                return "image/webp";

            return "image/jpeg";
        }

        [HttpPost] // POST
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<LerFuncionarioDto>> Adicionar([FromForm] CriarFuncionarioDto criarDto, CancellationToken cancellationToken = default)
        {
            try
            {
                LerFuncionarioDto lerDto = await _service.AdicionarAsync(criarDto, cancellationToken);
                return CreatedAtAction(nameof(ObterPorId), new { id = lerDto.FuncionarioID }, lerDto);
            }
            catch (DomainException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao cadastrar funcionário." });
            }
        }

        [HttpPut("{id:int}")] // PUT
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<LerFuncionarioDto>> Atualizar(int id, [FromForm] AtualizarFuncionarioDto atualizarDto, CancellationToken cancellationToken = default)
        {
            try
            {
                LerFuncionarioDto lerDto = await _service.AtualizarAsync(id, atualizarDto, cancellationToken);
                return Ok(lerDto);
            }
            catch (DomainException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao atualizar funcionário." });
            }
        }

        [HttpPatch("senha/{id:int}")] // PATCH
        public async Task<IActionResult> AtualizarSenha(int id, [FromBody] AtualizarSenhaDto atualizarDto, CancellationToken cancellationToken = default)
        {
            try
            {
                await _service.AtualizarSenhaAsync(id, atualizarDto, cancellationToken);
                return NoContent();
            }
            catch (DomainException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao atualizar senha." });
            }
        }

        [HttpDelete("{id:int}")] // DELETE
        public async Task<IActionResult> Remover(int id, CancellationToken cancellationToken = default)
        {
            try
            {
                await _service.DeletarAsync(id, cancellationToken);
                return NoContent();
            }
            catch (DomainException ex)
            {
                return NotFound(new { mensagem = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao remover funcionário." });
            }
        }
    }
}