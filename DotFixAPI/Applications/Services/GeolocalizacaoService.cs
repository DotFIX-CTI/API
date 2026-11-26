using System.Globalization;
using System.Text.Json;
using DotFixAPI.Exceptions;
using DotFixAPI.Interfaces;

namespace DotFixAPI.Applications.Services
{
	public class GeolocalizacaoService : IGeolocalizacaoService
	{
		private readonly HttpClient _httpClient;

		public GeolocalizacaoService(HttpClient httpClient)
		{
			_httpClient = httpClient;
			_httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("DotFixAPI/1.0");
		}

		public async Task<(string Logradouro, string Bairro, string Cidade, string Estado, decimal Latitude, decimal Longitude)> ObterDadosPorCepAsync(string cep, string? numero, CancellationToken cancellationToken = default)
		{
			string cepLimpo = cep.Replace("-", "").Trim();

			var viaCepResponse = await _httpClient.GetAsync($"https://viacep.com.br/ws/{cepLimpo}/json/", cancellationToken);
			if (!viaCepResponse.IsSuccessStatusCode)
				throw new DomainException("Erro ao consultar o ViaCEP.");

			var viaCepJson = await viaCepResponse.Content.ReadAsStringAsync(cancellationToken);
			using var docViaCep = JsonDocument.Parse(viaCepJson);

			if (docViaCep.RootElement.TryGetProperty("erro", out _))
				throw new DomainException("CEP não encontrado.");

			string logradouro = docViaCep.RootElement.GetProperty("logradouro").GetString() ?? "";
			string bairro = docViaCep.RootElement.GetProperty("bairro").GetString() ?? "";
			string cidade = docViaCep.RootElement.GetProperty("localidade").GetString() ?? "";
			string estado = docViaCep.RootElement.GetProperty("uf").GetString() ?? "";

			var coords = await ObterCoordenadasPorEnderecoAsync(logradouro, numero, cidade, estado, cancellationToken);

			return (logradouro, bairro, cidade, estado, coords.Latitude, coords.Longitude);
		}

		public async Task<(decimal Latitude, decimal Longitude)> ObterCoordenadasPorEnderecoAsync(string logradouro, string? numero, string cidade, string estado, CancellationToken cancellationToken = default)
		{
			string queryCompleta = Uri.EscapeDataString($"{logradouro}, {numero}, {cidade}, {estado}, Brasil");
			var coords = await ConsultarNominatimAsync(queryCompleta, cancellationToken);

			if (coords.Latitude == 0 && coords.Longitude == 0)
			{
				string queryRua = Uri.EscapeDataString($"{logradouro}, {cidade}, {estado}, Brasil");
				coords = await ConsultarNominatimAsync(queryRua, cancellationToken);
			}

			if (coords.Latitude == 0 && coords.Longitude == 0)
				throw new DomainException("Não foi possível localizar as coordenadas geográficas para este endereço.");

			return coords;
		}

		private async Task<(decimal Latitude, decimal Longitude)> ConsultarNominatimAsync(string queryEncoded, CancellationToken cancellationToken)
		{
			var response = await _httpClient.GetAsync($"https://nominatim.openstreetmap.org/search?q={queryEncoded}&format=json&limit=1", cancellationToken);
			if (!response.IsSuccessStatusCode)
				return (0, 0);

			var json = await response.Content.ReadAsStringAsync(cancellationToken);
			using var doc = JsonDocument.Parse(json);

			if (doc.RootElement.GetArrayLength() > 0)
			{
				var item = doc.RootElement[0];
				decimal lat = decimal.Parse(item.GetProperty("lat").GetString()!, CultureInfo.InvariantCulture);
				decimal lon = decimal.Parse(item.GetProperty("lon").GetString()!, CultureInfo.InvariantCulture);
				return (Math.Round(lat, 8), Math.Round(lon, 8));
			}

			return (0, 0);
		}
	}
}