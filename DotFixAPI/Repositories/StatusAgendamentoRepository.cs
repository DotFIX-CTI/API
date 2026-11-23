using DotFixAPI.Contexts;
using DotFixAPI.Domains;
using DotFixAPI.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DotFixAPI.Repositories
{
    public class StatusAgendamentoRepository : IStatusAgendamentoRepository
    {
        private readonly DotFixContext _context;

        public StatusAgendamentoRepository(DotFixContext context)
        {
            _context = context;
        }

        // GET
        public async Task<List<StatusAgendamento>> ListarAsync(CancellationToken cancellationToken = default)
        {
            return await _context.StatusAgendamento.ToListAsync(cancellationToken);
        }
    }
}