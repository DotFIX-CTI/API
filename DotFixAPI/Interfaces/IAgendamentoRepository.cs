using DotFixAPI.Domains;

namespace DotFixAPI.Interfaces
{
	public interface IAgendamentoRepository
	{
		Task<List<Agendamento>> ListarAsync(CancellationToken cancellationToken = default);
		Task<List<Agendamento>> ListarPorEquipeAsync(int equipeId, CancellationToken cancellationToken = default);
		Task<List<Agendamento>> ListarPorFuncionarioAsync(int funcionarioId, CancellationToken cancellationToken = default);
		Task<List<Agendamento>> ListarReagendamentosPendentesAsync(CancellationToken cancellationToken = default);
		Task<Agendamento?> ObterPorIdAsync(int id, CancellationToken cancellationToken = default);
		Task<StatusAgendamento?> ObterStatusPorNomeAsync(string nomeStatus, CancellationToken cancellationToken = default);
		Task AdicionarAsync(Agendamento agendamento, CancellationToken cancellationToken = default);
		Task AtualizarAsync(Agendamento agendamento, CancellationToken cancellationToken = default);
		Task DeletarAsync(Agendamento agendamento, CancellationToken cancellationToken = default);
		Task<List<Agendamento>> ObterPorPeriodoAsync(DateTime dataInicio, DateTime dataFim, CancellationToken cancellationToken = default);
		Task<SedeDaEmpresa?> ObterSedeAsync(CancellationToken cancellationToken = default);
	}
}