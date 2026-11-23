using DotFixAPI.Domains;
using DotFixAPI.DTOs;
using DotFixAPI.Exceptions;
using DotFixAPI.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DotFixAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SedeDaEmpresaController : ControllerBase
    {
        private readonly ISedeDaEmpresaRepository _repository;

        public SedeDaEmpresaController(ISedeDaEmpresaRepository repository)
        {
            _repository = repository;
        }

        [HttpGet] // GET
        public async Task<ActionResult<List<SedeDaEmpresaDto>>> Listar(CancellationToken cancellationToken = default)
        {
            try
            {
                List<SedeDaEmpresa> sedes = await _repository.ListarAsync(cancellationToken);

                List<SedeDaEmpresaDto> resultado = sedes.Select(s => new SedeDaEmpresaDto
                {
                    SedeDaEmpresaID = s.SedeDaEmpresaID,
                    CEP = s.CEP,
                    Numero = s.Numero,
                    Logradouro = s.Logradouro,
                    Bairro = s.Bairro,
                    Cidade = s.Cidade,
                    Estado = s.Estado,
                    Latitude = s.Latitude,
                    Longitude = s.Longitude
                }).ToList();

                return Ok(resultado);
            }
            catch (DomainException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao listar sedes da empresa." });
            }
        }
    }
}