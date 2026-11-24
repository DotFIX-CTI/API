using DotFixAPI.Domains;

namespace DotFixAPI.Interfaces
{
    public interface IStatusAgendamentoRepository
    {
        // GET
        Task<List<StatusAgendamento>> ListarAsync(CancellationToken cancellationToken = default);
    }
}