using DotFixAPI.Contexts;
using DotFixAPI.Domains;
using DotFixAPI.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DotFixAPI.Repositories
{
    public class FuncionarioRepository : IFuncionarioRepository
    {
        private readonly DotFixContext _context;

        public FuncionarioRepository(DotFixContext context) => _context = context;

        // Validações - Nome
        public async Task<bool> NomeExisteAsync(string nome, CancellationToken cancellationToken = default)
        {
            return await _context.Funcionario
                .AnyAsync(varAux => varAux.Nome == nome, cancellationToken);
        }

        // Validações - Email
        public async Task<bool> EmailExisteAsync(string email, CancellationToken cancellationToken = default)
        {
            return await _context.Funcionario
                .AnyAsync(varAux => varAux.Email == email, cancellationToken);
        }

        // GET
        public async Task<List<Funcionario>> ListarAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Funcionario
                .Include(f => f.TipoFuncionario)
                .Include(f => f.Equipe)
                .ToListAsync(cancellationToken);
        }

        // GET - ID
        public async Task<Funcionario?> ObterPorIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _context.Funcionario
                .Include(f => f.TipoFuncionario)
                .Include(f => f.Equipe)
                .FirstOrDefaultAsync(f => f.FuncionarioID == id, cancellationToken);
        }

        // GET - Nome
        public async Task<Funcionario?> ObterPorNomeAsync(string nome, CancellationToken cancellationToken = default)
        {
            return await _context.Funcionario
                .Include(f => f.TipoFuncionario)
                .Include(f => f.Equipe)
                .FirstOrDefaultAsync(varAux => varAux.Nome == nome, cancellationToken);
        }

        // GET - Email
        public async Task<Funcionario?> ObterPorEmailAsync(string email, CancellationToken cancellationToken = default)
        {
            var emailNormalizado = (email ?? string.Empty).Trim().ToLower();

            return await _context.Funcionario
                .Include(f => f.TipoFuncionario)
                .Include(f => f.Equipe)
                .FirstOrDefaultAsync(f => f.Email.ToLower() == emailNormalizado, cancellationToken);
        }

        // GET - Imagem
        public async Task<byte[]?> ObterImgAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _context.Funcionario
                .Where(varAux => varAux.FuncionarioID == id)
                .Select(varImg => varImg.Imagem)
                .FirstOrDefaultAsync(cancellationToken);
        }

        // POST
        public async Task AdicionarAsync(Funcionario funcionario, CancellationToken cancellationToken = default)
        {
            await _context.Funcionario.AddAsync(funcionario, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        // PUT
        public async Task AtualizarAsync(Funcionario funcionario, CancellationToken cancellationToken = default)
        {
            var existente = await _context.Funcionario
                .FirstOrDefaultAsync(f => f.FuncionarioID == funcionario.FuncionarioID, cancellationToken);

            if (existente == null)
                return;

            existente.Nome = funcionario.Nome;
            existente.Email = funcionario.Email;
            existente.TipoFuncionarioID = funcionario.TipoFuncionarioID;
            existente.EquipeID = funcionario.EquipeID;
            existente.Imagem = funcionario.Imagem;

            await _context.SaveChangesAsync(cancellationToken);
        }

        // PATCH
        public async Task AtualizarSenhaAsync(int id, byte[] senha, CancellationToken cancellationToken = default)
        {
            var usuarioBanco = await _context.Funcionario
                .FindAsync(new object?[] { id }, cancellationToken);

            if (usuarioBanco == null)
                return;

            usuarioBanco.Senha = senha;
            await _context.SaveChangesAsync(cancellationToken);
        }

        // DELETE
        public async Task RemoverAsync(int id, CancellationToken cancellationToken = default)
        {
            var usuarioBanco = await _context.Funcionario
                .FirstOrDefaultAsync(f => f.FuncionarioID == id, cancellationToken);

            if (usuarioBanco == null)
                return;

            _context.Funcionario.Remove(usuarioBanco);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}