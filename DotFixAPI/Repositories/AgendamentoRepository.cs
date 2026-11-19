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

        public List<Agendamento> Listar()
        {
            return _context.Agendamento
                .Include(e => e.Equipe)
                .Include(e => e.StatusAgendamento)
                .ToList();
        }
    }
}
