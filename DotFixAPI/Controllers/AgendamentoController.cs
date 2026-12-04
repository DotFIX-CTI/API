using System.Text.Json;
using DotFixAPI.Applications.Services;
using DotFixAPI.DTOs;
using DotFixAPI.Exceptions;
using DotFixAPI.Hubs;
using DotFixAPI.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace DotFixAPI.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class AgendamentoController : ControllerBase
	{
		private readonly AgendamentoService _service;
		private readonly IGeolocalizacaoService _geoService;
		private readonly IFormExtractionService _formExtractionService;
		private readonly IHubContext<NotificacaoHub> _hub;

		public AgendamentoController(
			AgendamentoService service,
			IGeolocalizacaoService geoService,
			IFormExtractionService formExtractionService,
			IHubContext<NotificacaoHub> hub)
		{
			_service = service;
			_geoService = geoService;
			_formExtractionService = formExtractionService;
			_hub = hub;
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

		[HttpGet("equipe/{equipeId:int}")]
		public async Task<ActionResult<List<LerAgendamentoDto>>> ListarPorEquipe(int equipeId, CancellationToken cancellationToken = default)
		{
			try
			{
				List<LerAgendamentoDto> agendamentos = await _service.ListarPorEquipeAsync(equipeId, cancellationToken);
				return Ok(agendamentos);
			}
			catch (DomainException ex)
			{
				return NotFound(new { mensagem = ex.Message });
			}
			catch (Exception)
			{
				return StatusCode(500, new { mensagem = "Erro interno ao listar agendamentos da equipe." });
			}
		}

		[HttpGet("funcionario/{funcionarioId:int}")]
		public async Task<ActionResult<List<LerAgendamentoDto>>> ListarPorFuncionario(int funcionarioId, CancellationToken cancellationToken = default)
		{
			try
			{
				List<LerAgendamentoDto> agendamentos = await _service.ListarPorFuncionarioAsync(funcionarioId, cancellationToken);
				return Ok(agendamentos);
			}
			catch (DomainException ex)
			{
				return BadRequest(new { mensagem = ex.Message });
			}
			catch (Exception)
			{
				return StatusCode(500, new { mensagem = "Erro interno ao listar agendamentos do funcionário." });
			}
		}

		// Mobile: Solicitar reagendamento
		[HttpPatch("{id:int}/solicitar-reagendamento")]
		public async Task<ActionResult<LerAgendamentoDto>> SolicitarReagendamento(
			int id,
			[FromBody] SolicitarReagendamentoDto dto,
			CancellationToken cancellationToken = default)
		{
			try
			{
				var atualizado = await _service.SolicitarReagendamentoAsync(id, dto, cancellationToken);

				// Web: notifica em tempo real para exibir o aviso e atualizar a lista
				await _hub.Clients.All.SendAsync("reagendamento-solicitado", atualizado, cancellationToken);

				return Ok(atualizado);
			}
			catch (DomainException ex)
			{
				return BadRequest(new { mensagem = ex.Message });
			}
			catch (Exception)
			{
				return StatusCode(500, new { mensagem = "Erro interno ao solicitar reagendamento." });
			}
		}

		// Web (Tela 1): Listar solicitações de reagendamento
		[HttpGet("reagendamentos-pendentes")]
		public async Task<ActionResult<List<LerAgendamentoDto>>> ListarReagendamentosPendentes(CancellationToken cancellationToken = default)
		{
			try
			{
				var lista = await _service.ListarReagendamentosPendentesAsync(cancellationToken);
				return Ok(lista);
			}
			catch (Exception)
			{
				return StatusCode(500, new { mensagem = "Erro interno ao listar reagendamentos pendentes." });
			}
		}

		// Web (Tela 2): Confirmar o reagendamento com a nova equipe e data escolhida
		[HttpPatch("{id:int}/confirmar-reagendamento")]
		public async Task<ActionResult<LerAgendamentoDto>> ConfirmarReagendamento(
			int id,
			[FromBody] ConfirmarReagendamentoDto dto,
			CancellationToken cancellationToken = default)
		{
			try
			{
				var atualizado = await _service.ConfirmarReagendamentoAsync(id, dto, cancellationToken);
				return Ok(atualizado);
			}
			catch (DomainException ex)
			{
				return BadRequest(new { mensagem = ex.Message });
			}
			catch (Exception)
			{
				return StatusCode(500, new { mensagem = "Erro interno ao confirmar reagendamento." });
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

		// Autofill: extrai os campos do formulário a partir de texto livre (não persiste no banco)
		[HttpPost("autofill")]
		[Authorize]
		public async Task<ActionResult<AutofillResponseDto>> Autofill([FromBody] AutofillRequestDto dto, CancellationToken cancellationToken = default)
		{
			try
			{
				AutofillResponseDto resposta = await _formExtractionService.ExtrairAsync(dto, cancellationToken);
				return Ok(resposta);
			}
			catch (DomainException ex)
			{
				return Problem(
					statusCode: StatusCodes.Status400BadRequest,
					title: "Requisição inválida.",
					detail: ex.Message);
			}
			catch (TimeoutException)
			{
				return Problem(
					statusCode: StatusCodes.Status504GatewayTimeout,
					title: "Serviço de IA indisponível.",
					detail: "O serviço de IA não respondeu dentro do tempo esperado. Tente novamente.");
			}
			catch (HttpRequestException)
			{
				return Problem(
					statusCode: StatusCodes.Status502BadGateway,
					title: "Falha no serviço de IA.",
					detail: "Não foi possível obter uma resposta válida do serviço de IA.");
			}
			catch (JsonException)
			{
				return Problem(
					statusCode: StatusCodes.Status502BadGateway,
					title: "Resposta inválida do serviço de IA.",
					detail: "O serviço de IA retornou uma resposta que não pôde ser interpretada.");
			}
			catch (Exception)
			{
				return Problem(
					statusCode: StatusCodes.Status500InternalServerError,
					title: "Erro interno.",
					detail: "Erro interno ao processar o preenchimento automático.");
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