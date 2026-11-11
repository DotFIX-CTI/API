using DotFixAPI.Domains;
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

        [HttpGet]
        public ActionResult<List<StatusAgendamento>> Listar()
        {
			try
			{
				var status = _repository.Listar();
				return Ok(status);
			}
			catch (DomainException ex)
			{
				return BadRequest(new { mensagem = ex.Message });
			}
		}
    }
}
