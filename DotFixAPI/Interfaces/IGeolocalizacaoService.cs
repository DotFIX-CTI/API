namespace DotFixAPI.Interfaces
{
	public interface IGeolocalizacaoService
	{
		Task<(string Logradouro, string Bairro, string Cidade, string Estado, decimal Latitude, decimal Longitude)> ObterDadosPorCepAsync(string cep, string? numero, CancellationToken cancellationToken = default);
		Task<(decimal Latitude, decimal Longitude)> ObterCoordenadasPorEnderecoAsync(string logradouro, string? numero, string cidade, string estado, CancellationToken cancellationToken = default);
	}
}