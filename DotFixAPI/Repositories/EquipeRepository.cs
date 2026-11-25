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

        // GET
        public async Task<List<Equipe>> ListarAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Equipe
                .Include(e => e.Funcionario)
                    .ThenInclude(f => f.TipoFuncionario)
                .Include(e => e.StatusEquipe)
                .ToListAsync(cancellationToken);
        }

        // GET - ID

        public async Task<Equipe?> ObterPorIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _context.Equipe
                .Include(e => e.Funcionario)
                    .ThenInclude(f => f.TipoFuncionario)
                .Include(e => e.StatusEquipe)
                .FirstOrDefaultAsync(e => e.EquipeID == id, cancellationToken);
        }

        // POST
        public async Task AdicionarAsync(Equipe equipe, CancellationToken cancellationToken = default)
        {
            await _context.Equipe.AddAsync(equipe, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        // PUT
        public async Task AtualizarAsync(Equipe equipe, CancellationToken cancellationToken = default)
        {
            _context.Equipe.Update(equipe);
            await _context.SaveChangesAsync(cancellationToken);
        }

        // DELETE
        public async Task DeletarAsync(Equipe equipe, CancellationToken cancellationToken = default)
        {
            _context.Equipe.Remove(equipe);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}