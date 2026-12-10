using System.ComponentModel.DataAnnotations;

namespace DotFixAPI.DTOs
{
	// POST /autofill - Mensagem livre enviada pelo cliente para preenchimento automático
	public class AutofillRequestDto
	{
		[Required(ErrorMessage = "A mensagem é obrigatória.")]
		[StringLength(2000, MinimumLength = 10, ErrorMessage = "A mensagem deve ter entre 10 e 2000 caracteres.")]
		public string Message { get; set; } = null!;

		public CamposAutofillDto? CurrentValues { get; set; }
	}

	// Campos do formulário de Agendamento devolvidos pela extração
	public class CamposAutofillDto
	{
		public string? NomeCliente { get; set; }
		public string? EmailCliente { get; set; }
		public string? TelefoneCliente { get; set; }
		public string? NomeServico { get; set; }
		public string? Descricao { get; set; }
		public string? CEP { get; set; }
		public string? Logradouro { get; set; }
		public string? Numero { get; set; }
		public string? Complemento { get; set; }
		public string? Bairro { get; set; }
		public string? Cidade { get; set; }
		public string? Estado { get; set; }
		public string? DataAgendamento { get; set; }
	}

	public class AutofillResponseDto
	{
		public CamposAutofillDto Campos { get; set; } = new();

		public List<string> MissingFields { get; set; } = new();

		public bool IsComplete { get; set; }
	}
}
