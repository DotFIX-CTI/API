using DotFixAPI.Contexts;
using DotFixAPI.Domains;
using DotFixAPI.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DotFixAPI.Repositories
{
    public class AgendamentoRepository : IAgendamentoRepository
    {
        private readonly DotFixContext _context;

        public AgendamentoRepository(DotFixContext context)
        {
            _context = context;
        }

        // GET
        public async Task<List<Agendamento>> ListarAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Agendamento
                .Include(a => a.Equipe)
                .Include(a => a.StatusAgendamento)
                .ToListAsync(cancellationToken);
        }
    }
}