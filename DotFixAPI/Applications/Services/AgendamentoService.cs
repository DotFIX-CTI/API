using DotFixAPI.Domains;
using DotFixAPI.DTOs;
using DotFixAPI.Exceptions;
using DotFixAPI.Interfaces;
using System.Globalization;

namespace DotFixAPI.Applications.Services
{
	public class AgendamentoService
	{
		private readonly IAgendamentoRepository _repository;
		private readonly IEquipeRepository _equipeRepository;
		private readonly IGeolocalizacaoService _geoService;

		private readonly TimeSpan _margemEntreServicos = TimeSpan.FromMinutes(90); // 1h30m
		private readonly TimeSpan _duracaoPadrao = TimeSpan.FromHours(1);

		public AgendamentoService(
			IAgendamentoRepository repository,
			IEquipeRepository equipeRepository,
			IGeolocalizacaoService geoService)
		{
			_repository = repository;
			_equipeRepository = equipeRepository;
			_geoService = geoService;
		}

		private static LerAgendamentoDto MapearParaLerDto(Agendamento agendamento)
		{
			return new LerAgendamentoDto
			{
				AgendamentoID = agendamento.AgendamentoID,
				NomeCliente = agendamento.NomeCliente,
				EmailCliente = agendamento.EmailCliente,
				TelefoneCliente = agendamento.TelefoneCliente,
				NomeServico = agendamento.NomeServico,
				Descricao = agendamento.Descricao,
				CEP = agendamento.CEP,
				Logradouro = agendamento.Logradouro,
				Bairro = agendamento.Bairro,
				Cidade = agendamento.Cidade,
				Estado = agendamento.Estado,
				Complemento = agendamento.Complemento,
				Numero = agendamento.Numero,
				DataAgendamento = agendamento.DataAgendamento.ToString("yyyy-MM-ddTHH:mm:ss"),
				Latitude = agendamento.Latitude.ToString(CultureInfo.InvariantCulture),
				Longitude = agendamento.Longitude.ToString(CultureInfo.InvariantCulture),
				JustificativaReagendamento = agendamento.JustificativaReagendamento,
				Equipe = agendamento.Equipe is null
					? null
					: new EquipeResumoDto
					{
						EquipeID = agendamento.Equipe.EquipeID,
						NomeEquipe = agendamento.Equipe.NomeEquipe
					},
				StatusAgendamento = agendamento.StatusAgendamento is null
					? null
					: new StatusAgendamentoDto
					{
						StatusAgendamentoID = agendamento.StatusAgendamento.StatusAgendamentoID,
						NomeStatus = agendamento.StatusAgendamento.NomeStatus
					}
			};
		}

		public async Task<List<LerAgendamentoDto>> ListarAsync(CancellationToken cancellationToken = default)
		{
			List<Agendamento> agendamentos = await _repository.ListarAsync(cancellationToken);
			return agendamentos.Select(MapearParaLerDto).ToList();
		}

		public async Task<List<LerAgendamentoDto>> ListarPorEquipeAsync(int equipeId, CancellationToken cancellationToken = default)
		{
			if (await _equipeRepository.ObterPorIdAsync(equipeId, cancellationToken) == null)
				throw new DomainException("Equipe não encontrada.");

			List<Agendamento> agendamentos = await _repository.ListarPorEquipeAsync(equipeId, cancellationToken);
			return agendamentos.Select(MapearParaLerDto).ToList();
		}

		public async Task<List<LerAgendamentoDto>> ListarPorFuncionarioAsync(int funcionarioId, CancellationToken cancellationToken = default)
		{
			List<Agendamento> agendamentos = await _repository.ListarPorFuncionarioAsync(funcionarioId, cancellationToken);
			return agendamentos.Select(MapearParaLerDto).ToList();
		}

		// 1. Mobile: Técnico solicita reagendamento com justificativa
		public async Task<LerAgendamentoDto> SolicitarReagendamentoAsync(int id, SolicitarReagendamentoDto dto, CancellationToken cancellationToken = default)
		{
			Agendamento? agendamento = await _repository.ObterPorIdAsync(id, cancellationToken);
			if (agendamento == null)
				throw new DomainException("Agendamento não encontrado.");

			StatusAgendamento statusReagendamento = await _repository.ObterStatusPorNomeAsync("Aguardando Reagendamento", cancellationToken)
				?? throw new DomainException("Status 'Aguardando Reagendamento' não cadastrado no banco de dados.");

			agendamento.JustificativaReagendamento = dto.Justificativa;
			agendamento.StatusAgendamentoID = statusReagendamento.StatusAgendamentoID;

			await _repository.AtualizarAsync(agendamento, cancellationToken);

			Agendamento? atualizado = await _repository.ObterPorIdAsync(id, cancellationToken);
			return MapearParaLerDto(atualizado!);
		}

		// 2. Web (Tela 1): Lista os agendamentos aguardando validação
		public async Task<List<LerAgendamentoDto>> ListarReagendamentosPendentesAsync(CancellationToken cancellationToken = default)
		{
			List<Agendamento> pendentes = await _repository.ListarReagendamentosPendentesAsync(cancellationToken);
			return pendentes.Select(MapearParaLerDto).ToList();
		}

		// 3. Web (Tela 2 - Botão "Agendar"): Confirma a nova data e equipe após validação
		public async Task<LerAgendamentoDto> ConfirmarReagendamentoAsync(int id, ConfirmarReagendamentoDto dto, CancellationToken cancellationToken = default)
		{
			Agendamento? agendamento = await _repository.ObterPorIdAsync(id, cancellationToken);
			if (agendamento == null)
				throw new DomainException("Agendamento não encontrado.");

			if (await _equipeRepository.ObterPorIdAsync(dto.EquipeID, cancellationToken) == null)
				throw new DomainException("Equipe selecionada não encontrada.");

			StatusAgendamento statusPendente = await _repository.ObterStatusPorNomeAsync("Pendente", cancellationToken)
				?? throw new DomainException("Status 'Pendente' não cadastrado no banco de dados.");

			await ValidarExpedienteEConflitoAsync(dto.EquipeID, dto.NovaDataAgendamento, id, cancellationToken);

			agendamento.EquipeID = dto.EquipeID;
			agendamento.DataAgendamento = dto.NovaDataAgendamento;
			agendamento.StatusAgendamentoID = statusPendente.StatusAgendamentoID;

			await _repository.AtualizarAsync(agendamento, cancellationToken);

			Agendamento? atualizado = await _repository.ObterPorIdAsync(id, cancellationToken);
			return MapearParaLerDto(atualizado!);
		}

		public async Task<LerAgendamentoDto> ObterPorIdAsync(int id, CancellationToken cancellationToken = default)
		{
			Agendamento? agendamento = await _repository.ObterPorIdAsync(id, cancellationToken);
			if (agendamento == null)
				throw new DomainException("Agendamento não encontrado.");

			return MapearParaLerDto(agendamento);
		}

		public async Task<SugestaoResponseDto> GerarSugestoesAsync(SugestaoRequestDto request, CancellationToken cancellationToken = default)
		{
			var coords = await _geoService.ObterCoordenadasPorEnderecoAsync(
				request.Logradouro, request.Numero, request.Cidade, request.Estado, cancellationToken);

			// Usa ListarAsync compatível com sua IEquipeRepository
			List<Equipe> equipes = await _equipeRepository.ListarAsync(cancellationToken);
			if (!equipes.Any())
				throw new DomainException("Nenhuma equipe cadastrada no sistema.");

			SedeDaEmpresa sede = await _repository.ObterSedeAsync(cancellationToken)
				?? throw new DomainException("Sede da empresa não cadastrada.");

			DateTime agora = DateTime.Now;
			DateTime hoje = agora.Date;
			DateTime limite = hoje.AddDays(90);
			List<Agendamento> agendamentos = await _repository.ObterPorPeriodoAsync(hoje, limite, cancellationToken);

			var candidatos = new List<(Equipe Equipe, DateTime DataHora, double Distancia, string Motivo)>();

			for (DateTime dia = hoje; dia <= limite; dia = dia.AddDays(1))
			{
				if (dia.DayOfWeek == DayOfWeek.Saturday || dia.DayOfWeek == DayOfWeek.Sunday)
					continue;

				// Define o início válido do dia (08:00, ou a próxima hora cheia se for hoje)
				DateTime inicioExp = DateTime.SpecifyKind(dia.AddHours(8), DateTimeKind.Unspecified);
				DateTime fimExp = DateTime.SpecifyKind(dia.AddHours(18), DateTimeKind.Unspecified);

				if (dia == hoje && agora >= inicioExp)
				{
					// Ex: Se são 10:33, o próximo horário válido de início é 11:00
					DateTime proximaHoraCheia = dia.AddHours(agora.Hour + 1);
					inicioExp = DateTime.SpecifyKind(proximaHoraCheia, DateTimeKind.Unspecified);
				}

				// Se já passou das 17:00 hoje, pula para amanhã
				if (inicioExp > fimExp.Subtract(_duracaoPadrao))
					continue;

				foreach (Equipe equipe in equipes)
				{
					var agsDoDia = agendamentos
						.Where(a => a.EquipeID == equipe.EquipeID && a.DataAgendamento.Date == dia.Date)
						.OrderBy(a => a.DataAgendamento)
						.ToList();

					// Caso 1: Equipe sem agendamentos no dia
					if (!agsDoDia.Any())
					{
						double distSede = CalcularDistanciaKm(
							(double)sede.Latitude, (double)sede.Longitude,
							(double)coords.Latitude, (double)coords.Longitude);

						candidatos.Add((equipe, inicioExp, distSede, $"Partida da Sede ({sede.Bairro})"));
						continue;
					}

					// Caso 2: Avalia janelas livres respeitando rigorosamente o expediente (08:00 às 18:00)
					for (int i = 0; i <= agsDoDia.Count; i++)
					{
						Agendamento? anterior = i > 0 ? agsDoDia[i - 1] : null;
						Agendamento? proximo = i < agsDoDia.Count ? agsDoDia[i] : null;

						DateTime livreInicio = anterior != null
							? anterior.DataAgendamento.Add(_duracaoPadrao).Add(_margemEntreServicos)
							: inicioExp;

						// TRAVA DE PISO: Nunca permite sugerir antes do início do expediente (08:00 ou hora atual)
						if (livreInicio < inicioExp)
							livreInicio = inicioExp;

						DateTime livreFim = proximo != null
							? proximo.DataAgendamento.Subtract(_margemEntreServicos)
							: fimExp;

						// TRAVA DE TETO: Nunca permite terminar depois das 18:00
						if (livreFim > fimExp)
							livreFim = fimExp;

						// Verifica se cabe 1h de atendimento dentro da janela válida
						if (livreFim - livreInicio >= _duracaoPadrao)
						{
							DateTime horarioSugerido = DateTime.SpecifyKind(livreInicio, DateTimeKind.Unspecified);

							Agendamento refAg = anterior ?? proximo!;
							double dist = CalcularDistanciaKm(
								(double)refAg.Latitude, (double)refAg.Longitude,
								(double)coords.Latitude, (double)coords.Longitude);

							string motivo = anterior != null
								? $"Após atendimento em {anterior.Bairro}"
								: $"Antes do atendimento em {proximo!.Bairro}";

							candidatos.Add((equipe, horarioSugerido, dist, motivo));
						}
					}
				}
			}

			var top5 = candidatos
				.OrderBy(c => c.Distancia)
				.ThenBy(c => c.DataHora)
				.Take(5)
				.Select(c => new CardSugestaoDto
				{
					EquipeID = c.Equipe.EquipeID,
					NomeEquipe = c.Equipe.NomeEquipe,
					DataHoraSugerida = c.DataHora,
					DistanciaKm = Math.Round(c.Distancia, 2),
					MotivoProximidade = c.Motivo
				})
				.ToList();

			return new SugestaoResponseDto
			{
				LatitudeDestino = coords.Latitude,
				LongitudeDestino = coords.Longitude,
				Sugestoes = top5
			};
		}

		public async Task<LerAgendamentoDto> AdicionarAsync(CriarAgendamentoDto dto, CancellationToken cancellationToken = default)
		{
			// 1. Valida se a equipe selecionada existe
			if (await _equipeRepository.ObterPorIdAsync(dto.EquipeID, cancellationToken) == null)
				throw new DomainException("Equipe selecionada não encontrada.");

			// 2. Valida expediente (08h às 18h, dias úteis) e conflitos de agenda (margem de 1h30m)
			await ValidarExpedienteEConflitoAsync(dto.EquipeID, dto.DataAgendamento, null, cancellationToken);

			// 3. Obtém automaticamente Latitude e Longitude pelo endereço informado
			var coords = await _geoService.ObterCoordenadasPorEnderecoAsync(
				dto.Logradouro, dto.Numero, dto.Cidade, dto.Estado, cancellationToken);

			// 4. Monta a entidade Agendamento
			var novoAgendamento = new Agendamento
			{
				NomeCliente = dto.NomeCliente,
				EmailCliente = dto.EmailCliente,
				TelefoneCliente = dto.TelefoneCliente,
				NomeServico = dto.NomeServico,
				Descricao = dto.Descricao,
				CEP = dto.CEP,
				Logradouro = dto.Logradouro,
				Bairro = dto.Bairro,
				Cidade = dto.Cidade,
				Estado = dto.Estado,
				Complemento = dto.Complemento,
				Numero = dto.Numero,
				Latitude = coords.Latitude,
				Longitude = coords.Longitude,
				EquipeID = dto.EquipeID,
				DataAgendamento = dto.DataAgendamento,
				StatusAgendamentoID = 2 // 2 = Pendente (1 = Concluído, 2 = Pendente, 3 = Atrasado, 4 = Cancelado)
			};

			// 5. Salva no banco e retorna o DTO mapeado com os dados completos (Equipe e Status)
			await _repository.AdicionarAsync(novoAgendamento, cancellationToken);

			Agendamento? criado = await _repository.ObterPorIdAsync(novoAgendamento.AgendamentoID, cancellationToken);
			return MapearParaLerDto(criado!);
		}

		public async Task<LerAgendamentoDto> AtualizarAsync(int id, AtualizarAgendamentoDto dto, CancellationToken cancellationToken = default)
		{
			Agendamento? agendamento = await _repository.ObterPorIdAsync(id, cancellationToken);
			if (agendamento == null)
				throw new DomainException("Agendamento não encontrado.");

			// Usa ObterPorIdAsync compatível com sua IEquipeRepository
			if (await _equipeRepository.ObterPorIdAsync(dto.EquipeID, cancellationToken) == null)
				throw new DomainException("Equipe selecionada não encontrada.");

			if (agendamento.DataAgendamento != dto.DataAgendamento || agendamento.EquipeID != dto.EquipeID)
			{
				await ValidarExpedienteEConflitoAsync(dto.EquipeID, dto.DataAgendamento, id, cancellationToken);
			}

			if (agendamento.CEP != dto.CEP || agendamento.Numero != dto.Numero)
			{
				var coords = await _geoService.ObterCoordenadasPorEnderecoAsync(
					dto.Logradouro, dto.Numero, dto.Cidade, dto.Estado, cancellationToken);
				agendamento.Latitude = coords.Latitude;
				agendamento.Longitude = coords.Longitude;
			}

			agendamento.NomeCliente = dto.NomeCliente;
			agendamento.EmailCliente = dto.EmailCliente;
			agendamento.TelefoneCliente = dto.TelefoneCliente;
			agendamento.NomeServico = dto.NomeServico;
			agendamento.Descricao = dto.Descricao;
			agendamento.CEP = dto.CEP;
			agendamento.Logradouro = dto.Logradouro;
			agendamento.Bairro = dto.Bairro;
			agendamento.Cidade = dto.Cidade;
			agendamento.Estado = dto.Estado;
			agendamento.Complemento = dto.Complemento;
			agendamento.Numero = dto.Numero;
			agendamento.DataAgendamento = dto.DataAgendamento;
			agendamento.EquipeID = dto.EquipeID;
			agendamento.StatusAgendamentoID = dto.StatusAgendamentoID;

			await _repository.AtualizarAsync(agendamento, cancellationToken);

			Agendamento? atualizado = await _repository.ObterPorIdAsync(id, cancellationToken);
			return MapearParaLerDto(atualizado!);
		}

		public async Task DeletarAsync(int id, CancellationToken cancellationToken = default)
		{
			Agendamento? agendamento = await _repository.ObterPorIdAsync(id, cancellationToken);
			if (agendamento == null)
				throw new DomainException("Agendamento não encontrado.");

			await _repository.DeletarAsync(agendamento, cancellationToken);
		}

		private async Task ValidarExpedienteEConflitoAsync(int equipeId, DateTime dataHora, int? ignorarId, CancellationToken cancellationToken)
		{
			if (dataHora.Date < DateTime.Today || dataHora.Date > DateTime.Today.AddDays(90))
				throw new DomainException("A data do agendamento deve estar entre hoje e os próximos 90 dias.");

			if (dataHora.DayOfWeek == DayOfWeek.Saturday || dataHora.DayOfWeek == DayOfWeek.Sunday)
				throw new DomainException("Não realizamos agendamentos aos finais de semana.");

			if (dataHora.Hour < 8 || dataHora.Hour > 17)
				throw new DomainException("O horário deve estar dentro do expediente (08:00 às 18:00).");

			var agendamentosNoDia = (await _repository.ObterPorPeriodoAsync(dataHora.Date, dataHora.Date.AddDays(1), cancellationToken))
				.Where(a => a.EquipeID == equipeId && a.AgendamentoID != ignorarId)
				.ToList();

			double intervaloMinimo = _duracaoPadrao.TotalMinutes + _margemEntreServicos.TotalMinutes;
			if (agendamentosNoDia.Any(a => Math.Abs((a.DataAgendamento - dataHora).TotalMinutes) < intervaloMinimo))
				throw new DomainException("A equipe já possui um agendamento próximo a este horário (margem mínima de 1h30m).");
		}

		private static double CalcularDistanciaKm(double lat1, double lon1, double lat2, double lon2)
		{
			const double R = 6371;
			double dLat = (lat2 - lat1) * Math.PI / 180.0;
			double dLon = (lon2 - lon1) * Math.PI / 180.0;

			double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
					   Math.Cos(lat1 * Math.PI / 180.0) * Math.Cos(lat2 * Math.PI / 180.0) *
					   Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

			double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
			return R * c;
		}
	}
}