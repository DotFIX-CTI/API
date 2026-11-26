using DotFixAPI.Domains;
using DotFixAPI.DTOs;
using DotFixAPI.Exceptions;
using DotFixAPI.Interfaces;

namespace DotFixAPI.Applications.Services
{
	public class EquipeService
	{
		private readonly IEquipeRepository _repository;
		private const string ENDERECO_SEDE = "Rua Salgado de Castro, 46 - Centro (Sede)";

		public EquipeService(IEquipeRepository repository)
		{
			_repository = repository;
		}

		private static LerEquipeDto MapearParaLerDto(Equipe equipe)
		{
			// Busca o último agendamento CONCLUÍDO na data de HOJE
			var ultimoConcluidoHoje = equipe.Agendamento?
				.Where(a => a.DataAgendamento.Date == DateTime.Today
						 && a.StatusAgendamento != null
						 && (a.StatusAgendamento.NomeStatus.ToLower() == "concluído"
						  || a.StatusAgendamento.NomeStatus.ToLower() == "concluido"))
				.OrderByDescending(a => a.DataAgendamento)
				.FirstOrDefault();

			string enderecoAtual;

			if (ultimoConcluidoHoje != null)
			{
				string numero = !string.IsNullOrWhiteSpace(ultimoConcluidoHoje.Numero)
					? $", {ultimoConcluidoHoje.Numero}"
					: "";
				string complemento = !string.IsNullOrWhiteSpace(ultimoConcluidoHoje.Complemento)
					? $" - {ultimoConcluidoHoje.Complemento}"
					: "";

				// Ex: "Av. Paulista, 1000 - 12º andar - Bela Vista"
				enderecoAtual = $"{ultimoConcluidoHoje.Logradouro}{numero}{complemento} - {ultimoConcluidoHoje.Bairro}";
			}
			else
			{
				enderecoAtual = ENDERECO_SEDE;
			}

			return new LerEquipeDto
			{
				EquipeID = equipe.EquipeID,
				NomeEquipe = equipe.NomeEquipe,
				EnderecoAtual = enderecoAtual,
				StatusEquipe = equipe.StatusEquipe is null
					? null
					: new StatusEquipeDto
					{
						StatusEquipeID = equipe.StatusEquipe.StatusEquipeID,
						NomeStatus = equipe.StatusEquipe.NomeStatus
					},
				Funcionarios = equipe.Funcionario?
					.Select(f => new FuncionarioResumoDto
					{
						FuncionarioID = f.FuncionarioID,
						Nome = f.Nome,
						Email = f.Email
					})
					.ToList() ?? new List<FuncionarioResumoDto>()
			};
		}

		public async Task<List<LerEquipeDto>> ListarAsync(CancellationToken cancellationToken = default)
		{
			List<Equipe> equipes = await _repository.ListarAsync(cancellationToken);
			return equipes.Select(MapearParaLerDto).ToList();
		}

		public async Task<LerEquipeDto> ObterPorIdAsync(int id, CancellationToken cancellationToken = default)
		{
			Equipe? equipe = await _repository.ObterPorIdAsync(id, cancellationToken);
			if (equipe == null)
				throw new DomainException("Equipe não encontrada");

			return MapearParaLerDto(equipe);
		}

		public async Task<LerEquipeDto> AdicionarAsync(CriarEquipeDto dto, CancellationToken cancellationToken = default)
		{
			if (string.IsNullOrWhiteSpace(dto.NomeEquipe))
				throw new DomainException("O nome da equipe é obrigatório");

			var novaEquipe = new Equipe
			{
				NomeEquipe = dto.NomeEquipe,
				StatusEquipeID = dto.StatusEquipeID
				// Se as colunas Latitude/Longitude ainda existirem como NOT NULL no banco, 
				// o C# já inicializa decimal como 0 automaticamente.
			};

			await _repository.AdicionarAsync(novaEquipe, cancellationToken);

			Equipe? equipeCriada = await _repository.ObterPorIdAsync(novaEquipe.EquipeID, cancellationToken);
			return MapearParaLerDto(equipeCriada!);
		}

		public async Task<LerEquipeDto> AtualizarAsync(int id, AtualizarEquipeDto dto, CancellationToken cancellationToken = default)
		{
			Equipe? equipe = await _repository.ObterPorIdAsync(id, cancellationToken);
			if (equipe == null)
				throw new DomainException("Equipe não encontrada");

			if (string.IsNullOrWhiteSpace(dto.NomeEquipe))
				throw new DomainException("O nome da equipe é obrigatório");

			equipe.NomeEquipe = dto.NomeEquipe;
			equipe.StatusEquipeID = dto.StatusEquipeID;

			await _repository.AtualizarAsync(equipe, cancellationToken);

			Equipe? equipeAtualizada = await _repository.ObterPorIdAsync(id, cancellationToken);
			return MapearParaLerDto(equipeAtualizada!);
		}

		public async Task DeletarAsync(int id, CancellationToken cancellationToken = default)
		{
			Equipe? equipe = await _repository.ObterPorIdAsync(id, cancellationToken);
			if (equipe == null)
				throw new DomainException("Equipe não encontrada");

			if (equipe.Funcionario != null && equipe.Funcionario.Any())
				throw new DomainException("Não é possível excluir uma equipe que possui funcionários vinculados");

			await _repository.DeletarAsync(equipe, cancellationToken);
		}
	}
}