namespace DotFixAPI.Applications.Configuracoes
{
	public class MailjetSettings
	{
		public const string SectionName = "Mailjet";

		public string BaseUrl { get; set; } = "https://api.mailjet.com/v3.1";

		public string ApiKey { get; set; } = string.Empty;

		public string ApiSecret { get; set; } = string.Empty;

		public string RemetenteEmail { get; set; } = string.Empty;

		public string RemetenteNome { get; set; } = "DotFix";

		public long TemplateId { get; set; }

		public int TimeoutSegundos { get; set; } = 30;
	}
}
