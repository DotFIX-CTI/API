using DotFixAPI.Contexts;
using DotFixAPI.Domains;
using DotFixAPI.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DotFixAPI.Repositories
{
    public class EquipeRepository : IEquipeRepository
    {
        // CONSTRUTORES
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
                .Include(e => e.Agendamento)
                    .ThenInclude(a => a.StatusAgendamento)
                .ToListAsync(cancellationToken);
        }

        // GET - ID
        public async Task<Equipe?> ObterPorIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _context.Equipe
                .Include(e => e.Funcionario)
                    .ThenInclude(f => f.TipoFuncionario)
                .Include(e => e.StatusEquipe)
                .Include(e => e.Agendamento)
                    .ThenInclude(a => a.StatusAgendamento)
                .FirstOrDefaultAsync(e => e.EquipeID == id, cancellationToken);
        }

        // GET - Imagem por ID
        public async Task<byte[]?> ObterImgAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _context.Equipe
                .Where(e => e.EquipeID == id)
                .Select(e => e.Imagem)
                .FirstOrDefaultAsync(cancellationToken);
        }

        // GET - IDs
        public async Task<List<Funcionario>> ObterFuncionariosPorIdsAsync(
            IEnumerable<int> ids,
            CancellationToken cancellationToken = default)
        {
            var distinctIds = ids.Distinct().ToList();
            if (distinctIds.Count == 0)
                return new List<Funcionario>();

            return await _context.Funcionario
                .Where(f => distinctIds.Contains(f.FuncionarioID))
                .ToListAsync(cancellationToken);
        }

        // GET - Por Equipe
        public async Task<List<Funcionario>> ObterFuncionariosPorEquipeIdAsync(
            int equipeId,
            CancellationToken cancellationToken = default)
        {
            return await _context.Funcionario
                .Where(f => f.EquipeID == equipeId)
                .ToListAsync(cancellationToken);
        }

        // POST
        public async Task AdicionarAsync(
            Equipe equipe,
            IEnumerable<int> funcionariosIds,
            CancellationToken cancellationToken = default)
        {
            await _context.Equipe.AddAsync(equipe, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            var ids = funcionariosIds.Distinct().ToList();
            if (ids.Count > 0)
            {
                var funcionarios = await _context.Funcionario
                    .Where(f => ids.Contains(f.FuncionarioID))
                    .ToListAsync(cancellationToken);

                foreach (var func in funcionarios)
                {
                    func.EquipeID = equipe.EquipeID;
                }

                await _context.SaveChangesAsync(cancellationToken);
            }
        }

        // PUT
        public async Task AtualizarAsync(
            Equipe equipe,
            IEnumerable<int>? funcionariosIds,
            CancellationToken cancellationToken = default)
        {
            if (funcionariosIds != null)
            {
                var novosIds = funcionariosIds.Distinct().ToHashSet();

                var atuais = await _context.Funcionario
                    .Where(f => f.EquipeID == equipe.EquipeID)
                    .ToListAsync(cancellationToken);

                foreach (var func in atuais)
                {
                    if (!novosIds.Contains(func.FuncionarioID))
                        func.EquipeID = null;
                }

                var selecionados = await _context.Funcionario
                    .Where(f => novosIds.Contains(f.FuncionarioID))
                    .ToListAsync(cancellationToken);

                foreach (var func in selecionados)
                {
                    func.EquipeID = equipe.EquipeID;
                }
            }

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