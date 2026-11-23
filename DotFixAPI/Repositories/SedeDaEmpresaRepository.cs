using DotFixAPI.Contexts;
using DotFixAPI.Domains;
using DotFixAPI.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DotFixAPI.Repositories
{
    public class SedeDaEmpresaRepository : ISedeDaEmpresaRepository
    {
        private readonly DotFixContext _context;

        public SedeDaEmpresaRepository(DotFixContext context)
        {
            _context = context;
        }

        // GET
        public async Task<List<SedeDaEmpresa>> ListarAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SedeDaEmpresa.ToListAsync(cancellationToken);
        }
    }
}