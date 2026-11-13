using DotFixAPI.Contexts;
using DotFixAPI.Domains;
using DotFixAPI.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DotFixAPI.Repositories
{
    public class EquipeRepository : IEquipeRepository
    {
        private readonly DotFixContext _context;

        public EquipeRepository(DotFixContext context)
        { 
            _context = context;
        }

        public void Adicionar(Equipe equipe)
        {
            _context.Equipe.Add(equipe);
            _context.SaveChanges();
        }

        public void Atualizar(Equipe equipe)
        {
            _context.Equipe.Update(equipe);
            _context.SaveChanges();
        }

        public void Deletar(Equipe equipe)
        {
            _context.Equipe.Remove(equipe);
            _context.SaveChanges();
        }

        public List<Equipe> Listar()
        {
            return _context.Equipe
                .Include(e => e.Funcionario)
                .Include(e => e.StatusEquipe)
                .ToList();
        }

        public Equipe? ObterPorId(int id)
        {
            return _context.Equipe
                    .Include(e => e.Funcionario)
					.Include(e => e.StatusEquipe)
					.FirstOrDefault(e => e.EquipeID == id);
        }
    }
}
