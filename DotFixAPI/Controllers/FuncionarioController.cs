using DotFixAPI.Applications.Conversao;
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

        // GET
        [HttpGet]
        public async Task<ActionResult<List<LerFuncionarioDto>>> Listar(CancellationToken cancellationToken = default)
        {
            List<LerFuncionarioDto> lista = await _service.ListarAsync(cancellationToken);
            return Ok(lista);
        }

        // GET - ID
        [HttpGet("{id:int}")]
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

        // GET - Imagem por ID
        [HttpGet("imagem/{id:int}")]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public async Task<IActionResult> ObterImagem(int id, CancellationToken cancellationToken = default)
        {
            try
            {
                byte[]? bytes = await _service.ObterImagemAsync(id, cancellationToken);
                if (bytes == null || bytes.Length == 0)
                {
                    return NoContent();
                }

                string contentType = ImagemByte.ObterMimeType(bytes);
                return File(bytes, contentType);
            }
            catch (DomainException)
            {
                return NoContent();
            }
            catch (Exception)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao buscar imagem do funcionário." });
            }
        }

        // POST
        [HttpPost]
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

        // PUT
        [HttpPut("{id:int}")]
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

        // PATCH
        [HttpPatch("senha/{id:int}")]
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

        // DELETE
        [HttpDelete("{id:int}")]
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