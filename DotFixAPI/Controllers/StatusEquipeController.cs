using DotFixAPI.Domains;
using DotFixAPI.Exceptions;
using DotFixAPI.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
/// GET api/StatusEquipe
/// <summary>
/// Lista os itens de StatusEquipe
/// </summary>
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

        [HttpGet]
        public ActionResult<List<StatusEquipe>> Listar()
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
