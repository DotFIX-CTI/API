using DotFixAPI.Contexts;
using DotFixAPI.Domains;
using DotFixAPI.Interfaces;

namespace DotFixAPI.Repositories
{
    public class StatusEquipeRepository : IStatusEquipeRepository
    {
        private readonly DotFixContext _context;

        public StatusEquipeRepository(DotFixContext context)
        {
            _context = context;
        }

        public List<StatusEquipe> Listar()
        {
            return _context.StatusEquipe.ToList();
        }

    }
}
