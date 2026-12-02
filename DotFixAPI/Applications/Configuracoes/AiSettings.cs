namespace DotFixAPI.Applications.Configuracoes
{
	public class AiSettings
	{
		public const string SectionName = "Ai";

		public string Endpoint { get; set; } = string.Empty;

		public string ApiKey { get; set; } = string.Empty;

		public string Model { get; set; } = string.Empty;

		public int TimeoutSegundos { get; set; } = 30;
	}
}
