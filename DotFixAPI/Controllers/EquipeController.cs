using DotFixAPI.Applications.Services;
using DotFixAPI.DTOs.EquipeDto;
using DotFixAPI.Exceptions;
using Microsoft.AspNetCore.Http;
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

        [HttpGet]
        public ActionResult<List<LerEquipeDto>> Listar()
        {
            try
            {
                var equipes = _service.Listar();
                return Ok(equipes);
            }
            catch (DomainException ex)
            { 
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public ActionResult<LerEquipeDto> ObterPorId(int id)
        {
			try
			{
				var equipe = _service.ObterPorId(id);
				return Ok(equipe);
			}
			catch (DomainException ex)
			{
				return NotFound(new { mensagem = ex.Message });
			}
		}

        [HttpPost]
        public ActionResult<LerEquipeDto> Adicionar([FromBody] CriarEquipeDto equipeDto)
        {
			try
			{
				var equipeCriada = _service.Adicionar(equipeDto);
				return StatusCode(201, equipeCriada);
			}
			catch (DomainException ex)
			{
				return BadRequest(new { mensagem = ex.Message });
			}
		}

        [HttpPut("{id}")]
        public ActionResult<LerEquipeDto> Atualizar(int id, [FromBody] AtualizarEquipeDto dto)
        {
			try
			{
				var equipeAtualizada = _service.Atualizar(id, dto);
				return Ok(equipeAtualizada);
			}
			catch (DomainException ex)
			{
				return BadRequest(new { mensagem = ex.Message });
			}
		}

        [HttpDelete("{id}")]
        public ActionResult Deletar(int id)
        {
			try
			{
				_service.Deletar(id);	
				return NoContent();
			}
			catch (DomainException ex)
			{
				return BadRequest(new { mensagem = ex.Message });
			}
		}
    }
}
