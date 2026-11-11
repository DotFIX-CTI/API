using DotFixAPI.Contexts;
using DotFixAPI.Domains;
using DotFixAPI.Interfaces;

namespace DotFixAPI.Repositories
{
    public class StatusAgendamentoRepository : IStatusAgendamentoRepository
    {
        private readonly DotFixContext _context;

        public StatusAgendamentoRepository(DotFixContext context)
        { 
            _context = context;
        }

        public List<StatusAgendamento> Listar()
        {
            return _context.StatusAgendamento.ToList();
        }
    }
}
