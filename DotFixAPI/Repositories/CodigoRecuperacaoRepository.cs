using DotFixAPI.Contexts;
using DotFixAPI.Domains;
using DotFixAPI.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DotFixAPI.Repositories
{
	public class CodigoRecuperacaoRepository : ICodigoRecuperacaoRepository
	{
		private readonly DotFixContext _context;

		public CodigoRecuperacaoRepository(DotFixContext context) => _context = context;

		// POST
		public async Task AdicionarAsync(CodigoRecuperacaoSenha codigo, CancellationToken cancellationToken = default)
		{
			await _context.CodigoRecuperacaoSenha.AddAsync(codigo, cancellationToken);
			await _context.SaveChangesAsync(cancellationToken);
		}

		// GET - código válido (não usado e não expirado)
		public async Task<CodigoRecuperacaoSenha?> ObterValidoAsync(int funcionarioId, string codigoHash, CancellationToken cancellationToken = default)
		{
			DateTime agora = DateTime.UtcNow;

			return await _context.CodigoRecuperacaoSenha
				.FirstOrDefaultAsync(c =>
					c.FuncionarioID == funcionarioId &&
					c.CodigoHash == codigoHash &&
					!c.Usado &&
					c.ExpiraEm > agora,
					cancellationToken);
		}

		// PATCH - invalida códigos pendentes do funcionário
		public async Task InutilizarPendentesAsync(int funcionarioId, CancellationToken cancellationToken = default)
		{
			await _context.CodigoRecuperacaoSenha
				.Where(c => c.FuncionarioID == funcionarioId && !c.Usado)
				.ExecuteUpdateAsync(setter => setter.SetProperty(c => c.Usado, true), cancellationToken);
		}

		// PATCH - marca um código como usado
		public async Task MarcarComoUsadoAsync(long codigoRecuperacaoSenhaId, CancellationToken cancellationToken = default)
		{
			await _context.CodigoRecuperacaoSenha
				.Where(c => c.CodigoRecuperacaoSenhaID == codigoRecuperacaoSenhaId)
				.ExecuteUpdateAsync(setter => setter.SetProperty(c => c.Usado, true), cancellationToken);
		}
	}
}
