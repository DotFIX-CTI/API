using DotFixAPI.Domains;

namespace DotFixAPI.Interfaces
{
    public interface IEquipeRepository
    {
        // GET
        Task<List<Equipe>> ListarAsync(CancellationToken cancellationToken = default);

        // GET - ID
        Task<Equipe?> ObterPorIdAsync(int id, CancellationToken cancellationToken = default);

        // GET - Imagem por ID
        Task<byte[]?> ObterImgAsync(int id, CancellationToken cancellationToken = default);

        // GET - IDs
        Task<List<Funcionario>> ObterFuncionariosPorIdsAsync(IEnumerable<int> ids, CancellationToken cancellationToken = default);

        // GET - Por Equipe
        Task<List<Funcionario>> ObterFuncionariosPorEquipeIdAsync(int equipeId, CancellationToken cancellationToken = default);

        // POST
        Task AdicionarAsync(Equipe equipe, IEnumerable<int> funcionariosIds, CancellationToken cancellationToken = default);

        // PUT
        Task AtualizarAsync(Equipe equipe, IEnumerable<int>? funcionariosIds, CancellationToken cancellationToken = default);

        // DELETE
        Task DeletarAsync(Equipe equipe, CancellationToken cancellationToken = default);
    }
}