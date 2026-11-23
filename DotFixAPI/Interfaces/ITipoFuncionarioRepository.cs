using DotFixAPI.Domains;

namespace DotFixAPI.Interfaces
{
    public interface ITipoFuncionarioRepository
    {
        // GET
        Task<List<TipoFuncionario>> ListarAsync(CancellationToken cancellationToken = default);
    }
}