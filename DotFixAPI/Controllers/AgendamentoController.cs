using DotFixAPI.Applications.Services;
using DotFixAPI.DTOs.AgendamentoDTO;
using DotFixAPI.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace DotFixAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AgendamentoController : ControllerBase
    {
        private readonly AgendamentoService _service;

        public AgendamentoController(AgendamentoService service)
        {
            _service = service;
        }

        [HttpGet]
        public ActionResult<List<LerAgendamentoDto>> Listar()
        {
            try
            {
                var Agendamentos = _service.Listar();
                return Ok(Agendamentos);
            }
            catch (DomainException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }
    }
}
