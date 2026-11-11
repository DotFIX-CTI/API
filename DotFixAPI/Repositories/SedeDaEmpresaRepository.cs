using DotFixAPI.Contexts;
using DotFixAPI.Domains;
using DotFixAPI.Interfaces;

namespace DotFixAPI.Repositories
{
    public class SedeDaEmpresaRepository : ISedeDaEmpresaRepository
    {
        private readonly DotFixContext _context;

        public SedeDaEmpresaRepository(DotFixContext context)
        { 
            _context = context;
        }

        public List<SedeDaEmpresa> Listar()
        {
            return _context.SedeDaEmpresa.ToList();
        }
    }
}
