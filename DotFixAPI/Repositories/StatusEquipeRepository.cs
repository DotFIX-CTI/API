using DotFixAPI.Contexts;
using DotFixAPI.Domains;
using DotFixAPI.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DotFixAPI.Repositories
{
    public class StatusEquipeRepository : IStatusEquipeRepository
    {
        private readonly DotFixContext _context;

        public StatusEquipeRepository(DotFixContext context)
        {
            _context = context;
        }

        // GET
        public async Task<List<StatusEquipe>> ListarAsync(CancellationToken cancellationToken = default)
        {
            return await _context.StatusEquipe.ToListAsync(cancellationToken);
        }
    }
}