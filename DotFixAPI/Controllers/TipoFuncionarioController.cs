using System.Net;
using DotFixAPI.Domains;
using DotFixAPI.Exceptions;
using DotFixAPI.Interfaces;
using Microsoft.AspNetCore.Http;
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

        [HttpGet]
        public ActionResult<List<TipoFuncionario>> Listar()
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
