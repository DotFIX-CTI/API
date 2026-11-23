using DotFixAPI.Domains;

namespace DotFixAPI.Interfaces
{
    public interface IAgendamentoRepository
    {
        // GET
        Task<List<Agendamento>> ListarAsync(CancellationToken cancellationToken = default);
    }
}