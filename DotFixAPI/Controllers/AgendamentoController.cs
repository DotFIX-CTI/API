using DotFixAPI.Applications.Services;
using DotFixAPI.DTOs;
using DotFixAPI.Exceptions;
using DotFixAPI.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DotFixAPI.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class AgendamentoController : ControllerBase
	{
		private readonly AgendamentoService _service;
		private readonly IGeolocalizacaoService _geoService;

		public AgendamentoController(AgendamentoService service, IGeolocalizacaoService geoService)
		{
			_service = service;
			_geoService = geoService;
		}

		[HttpGet]
		public async Task<ActionResult<List<LerAgendamentoDto>>> Listar(CancellationToken cancellationToken = default)
		{
			try
			{
				List<LerAgendamentoDto> agendamentos = await _service.ListarAsync(cancellationToken);
				return Ok(agendamentos);
			}
			catch (DomainException ex)
			{
				return BadRequest(new { mensagem = ex.Message });
			}
			catch (Exception)
			{
				return StatusCode(500, new { mensagem = "Erro interno ao listar agendamentos." });
			}
		}

		[HttpGet("{id:int}")]
		public async Task<ActionResult<LerAgendamentoDto>> ObterPorId(int id, CancellationToken cancellationToken = default)
		{
			try
			{
				LerAgendamentoDto agendamento = await _service.ObterPorIdAsync(id, cancellationToken);
				return Ok(agendamento);
			}
			catch (DomainException ex)
			{
				return NotFound(new { mensagem = ex.Message });
			}
			catch (Exception)
			{
				return StatusCode(500, new { mensagem = "Erro interno ao buscar agendamento." });
			}
		}

		[HttpGet("consultar-cep/{cep}")]
		public async Task<ActionResult> ConsultarCep(string cep, [FromQuery] string? numero = null, CancellationToken cancellationToken = default)
		{
			try
			{
				var dados = await _geoService.ObterDadosPorCepAsync(cep, numero, cancellationToken);
				return Ok(new
				{
					logradouro = dados.Logradouro,
					bairro = dados.Bairro,
					cidade = dados.Cidade,
					estado = dados.Estado,
					latitude = dados.Latitude,
					longitude = dados.Longitude
				});
			}
			catch (DomainException ex)
			{
				return BadRequest(new { mensagem = ex.Message });
			}
			catch (Exception)
			{
				return StatusCode(500, new { mensagem = "Erro interno ao consultar CEP." });
			}
		}

		[HttpPost("sugerir")]
		public async Task<ActionResult<SugestaoResponseDto>> Sugerir([FromBody] SugestaoRequestDto dto, CancellationToken cancellationToken = default)
		{
			try
			{
				SugestaoResponseDto sugestoes = await _service.GerarSugestoesAsync(dto, cancellationToken);
				return Ok(sugestoes);
			}
			catch (DomainException ex)
			{
				return BadRequest(new { mensagem = ex.Message });
			}
			catch (Exception ex)
			{
				return StatusCode(500, new
				{
					mensagem = "Erro interno ao gerar sugestões de equipes.",
					detalhe = ex.Message,
					inner = ex.InnerException?.Message
				});
			}
		}

		[HttpPost]
		public async Task<ActionResult<LerAgendamentoDto>> Adicionar([FromBody] CriarAgendamentoDto dto, CancellationToken cancellationToken = default)
		{
			try
			{
				LerAgendamentoDto criado = await _service.AdicionarAsync(dto, cancellationToken);
				return CreatedAtAction(nameof(ObterPorId), new { id = criado.AgendamentoID }, criado);
			}
			catch (DomainException ex)
			{
				return BadRequest(new { mensagem = ex.Message });
			}
			catch (Exception)
			{
				return StatusCode(500, new { mensagem = "Erro interno ao criar agendamento." });
			}
		}

		[HttpPut("{id:int}")]
		public async Task<ActionResult<LerAgendamentoDto>> Atualizar(int id, [FromBody] AtualizarAgendamentoDto dto, CancellationToken cancellationToken = default)
		{
			try
			{
				LerAgendamentoDto atualizado = await _service.AtualizarAsync(id, dto, cancellationToken);
				return Ok(atualizado);
			}
			catch (DomainException ex)
			{
				return BadRequest(new { mensagem = ex.Message });
			}
			catch (Exception)
			{
				return StatusCode(500, new { mensagem = "Erro interno ao atualizar agendamento." });
			}
		}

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
				return StatusCode(500, new { mensagem = "Erro interno ao deletar agendamento." });
			}
		}
	}
}