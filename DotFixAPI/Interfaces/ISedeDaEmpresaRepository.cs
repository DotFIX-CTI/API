using DotFixAPI.Domains;

namespace DotFixAPI.Interfaces
{
    public interface ISedeDaEmpresaRepository
    {
        // GET
        Task<List<SedeDaEmpresa>> ListarAsync(CancellationToken cancellationToken = default);
    }
}