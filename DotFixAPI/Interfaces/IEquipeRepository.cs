using DotFixAPI.Domains;

namespace DotFixAPI.Interfaces
{
    public interface IEquipeRepository
    {
        // GET
        Task<List<Equipe>> ListarAsync(CancellationToken cancellationToken = default);

        // GET - ID
        Task<Equipe?> ObterPorIdAsync(int id, CancellationToken cancellationToken = default);

        // POST
        Task AdicionarAsync(Equipe equipe, CancellationToken cancellationToken = default);

        // PUT
        Task AtualizarAsync(Equipe equipe, CancellationToken cancellationToken = default);

        //DELETE
        Task DeletarAsync(Equipe equipe, CancellationToken cancellationToken = default);
    }
}