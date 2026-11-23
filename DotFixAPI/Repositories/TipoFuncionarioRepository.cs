using DotFixAPI.Contexts;
using DotFixAPI.Domains;
using DotFixAPI.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DotFixAPI.Repositories
{
    public class TipoFuncionarioRepository : ITipoFuncionarioRepository
    {
        private readonly DotFixContext _context;

        public TipoFuncionarioRepository(DotFixContext context)
        {
            _context = context;
        }

        // GET
        public async Task<List<TipoFuncionario>> ListarAsync(CancellationToken cancellationToken = default)
        {
            return await _context.TipoFuncionario.ToListAsync(cancellationToken);
        }
    }
}