namespace DotFixAPI.Interfaces
{
	public interface IEmailService
	{
		Task EnviarCodigoRecuperacaoAsync(string nomeDestinatario, string emailDestinatario, string codigo, CancellationToken cancellationToken = default);
	}
}
