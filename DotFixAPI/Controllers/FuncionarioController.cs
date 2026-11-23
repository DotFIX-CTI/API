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