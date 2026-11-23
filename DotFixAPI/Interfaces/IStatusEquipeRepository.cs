using DotFixAPI.Domains;

namespace DotFixAPI.Interfaces
{
    public interface IStatusEquipeRepository
    {
        // GET
        Task<List<StatusEquipe>> ListarAsync(CancellationToken cancellationToken = default);
    }
}