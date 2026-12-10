using DotFixAPI.Domains;

namespace DotFixAPI.Interfaces
{
	public interface ICodigoRecuperacaoRepository
	{
		// POST
		Task AdicionarAsync(CodigoRecuperacaoSenha codigo, CancellationToken cancellationToken = default);

		// GET - código válido (não usado e não expirado)
		Task<CodigoRecuperacaoSenha?> ObterValidoAsync(int funcionarioId, string codigoHash, CancellationToken cancellationToken = default);

		// PATCH - invalida códigos pendentes do funcionário
		Task InutilizarPendentesAsync(int funcionarioId, CancellationToken cancellationToken = default);

		// PATCH - marca um código como usado
		Task MarcarComoUsadoAsync(long codigoRecuperacaoSenhaId, CancellationToken cancellationToken = default);
	}
}
