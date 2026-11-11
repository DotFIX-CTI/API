using DotFixAPI.Contexts;
using DotFixAPI.Domains;
using DotFixAPI.Interfaces;

namespace DotFixAPI.Repositories
{
    public class TipoFuncionarioRepository : ITipoFuncionarioRepository
    {
        private readonly DotFixContext _context;

        public TipoFuncionarioRepository(DotFixContext context)
        {
            _context = context;
        }

        public List<TipoFuncionario> Listar()
        {
            return _context.TipoFuncionario.ToList();
        }
    }
}
