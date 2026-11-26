using System.ComponentModel.DataAnnotations;

namespace DotFixAPI.DTOs
{
	// GET - Leitura completa do agendamento
	public class LerAgendamentoDto
	{
		public int AgendamentoID { get; set; }
		public string NomeCliente { get; set; } = null!;
		public string EmailCliente { get; set; } = null!;
		public string TelefoneCliente { get; set; } = null!;
		public string NomeServico { get; set; } = null!;
		public string? Descricao { get; set; }
		public string CEP { get; set; } = null!;
		public string Logradouro { get; set; } = null!;
		public string Bairro { get; set; } = null!;
		public string Cidade { get; set; } = null!;
		public string Estado { get; set; } = null!;
		public string? Complemento { get; set; }
		public string? Numero { get; set; }
		public string DataAgendamento { get; set; } = null!;
		public string Latitude { get; set; } = null!;
		public string Longitude { get; set; } = null!;
		public string? JustificativaReagendamento { get; set; }
		public EquipeResumoDto? Equipe { get; set; }
		public StatusAgendamentoDto? StatusAgendamento { get; set; }
	}

	public class EquipeResumoDto
	{
		public int EquipeID { get; set; }
		public string NomeEquipe { get; set; } = null!;
	}

	public class StatusAgendamentoDto
	{
		public int StatusAgendamentoID { get; set; }
		public string NomeStatus { get; set; } = null!;
	}

	// POST /sugerir - Enviado ao clicar em "Próximo" (Fim da Etapa 2)
	public class SugestaoRequestDto
	{
		[Required(ErrorMessage = "O CEP é obrigatório.")]
		public string CEP { get; set; } = null!;

		[Required(ErrorMessage = "O logradouro é obrigatório.")]
		public string Logradouro { get; set; } = null!;

		[Required(ErrorMessage = "O bairro é obrigatório.")]
		public string Bairro { get; set; } = null!;

		[Required(ErrorMessage = "A cidade é obrigatória.")]
		public string Cidade { get; set; } = null!;

		[Required(ErrorMessage = "O estado é obrigatório.")]
		public string Estado { get; set; } = null!;

		public string? Numero { get; set; }
	}

	// Resposta do /sugerir - Preenche os 5 cards e o estado da Etapa 3
	public class SugestaoResponseDto
	{
		public decimal LatitudeDestino { get; set; }
		public decimal LongitudeDestino { get; set; }
		public List<CardSugestaoDto> Sugestoes { get; set; } = new();
	}

	public class CardSugestaoDto
	{
		public int EquipeID { get; set; }
		public string NomeEquipe { get; set; } = null!;
		public DateTime DataHoraSugerida { get; set; }
		public double DistanciaKm { get; set; }
		public string MotivoProximidade { get; set; } = null!;
	}

	// POST - Enviado ao clicar em "Agendar" (Consolida Etapas 1, 2 e 3)
	public class CriarAgendamentoDto
	{
		// Etapa 1 - Cliente
		[Required(ErrorMessage = "O nome do cliente é obrigatório.")]
		[StringLength(100)]
		public string NomeCliente { get; set; } = null!;

		[Required(ErrorMessage = "O e-mail do cliente é obrigatório.")]
		[EmailAddress(ErrorMessage = "E-mail inválido.")]
		[StringLength(150)]
		public string EmailCliente { get; set; } = null!;

		[Required(ErrorMessage = "O telefone do cliente é obrigatório.")]
		[StringLength(15)]
		public string TelefoneCliente { get; set; } = null!;

		// Etapa 2 - Problema & Local
		[Required(ErrorMessage = "O nome do serviço é obrigatório.")]
		[StringLength(100)]
		public string NomeServico { get; set; } = null!;

		public string? Descricao { get; set; }

		[Required(ErrorMessage = "O CEP é obrigatório.")]
		public string CEP { get; set; } = null!;

		[Required(ErrorMessage = "O logradouro é obrigatório.")]
		public string Logradouro { get; set; } = null!;

		[Required(ErrorMessage = "O bairro é obrigatório.")]
		public string Bairro { get; set; } = null!;

		[Required(ErrorMessage = "A cidade é obrigatória.")]
		public string Cidade { get; set; } = null!;

		[Required(ErrorMessage = "O estado é obrigatório.")]
		public string Estado { get; set; } = null!;

		public string? Complemento { get; set; }
		public string? Numero { get; set; }

		// Etapa 3 - Agendamento
		[Range(1, int.MaxValue, ErrorMessage = "Selecione uma equipe válida.")]
		public int EquipeID { get; set; }

		[Required(ErrorMessage = "A data e hora do agendamento são obrigatórias.")]
		public DateTime DataAgendamento { get; set; }
	}

	// PUT - Atualização completa
	public class AtualizarAgendamentoDto
	{
		[Required]
		public string NomeCliente { get; set; } = null!;
		[Required, EmailAddress]
		public string EmailCliente { get; set; } = null!;
		[Required]
		public string TelefoneCliente { get; set; } = null!;
		[Required]
		public string NomeServico { get; set; } = null!;
		public string? Descricao { get; set; }
		[Required]
		public string CEP { get; set; } = null!;
		[Required]
		public string Logradouro { get; set; } = null!;
		[Required]
		public string Bairro { get; set; } = null!;
		[Required]
		public string Cidade { get; set; } = null!;
		[Required]
		public string Estado { get; set; } = null!;
		public string? Complemento { get; set; }
		public string? Numero { get; set; }
		public DateTime DataAgendamento { get; set; }
		[Range(1, int.MaxValue)]
		public int EquipeID { get; set; }
		[Range(1, int.MaxValue)]
		public int StatusAgendamentoID { get; set; }
	}

	public class SolicitarReagendamentoDto
	{
		[Required(ErrorMessage = "A justificativa é obrigatória para solicitar reagendamento.")]
		public string Justificativa { get; set; } = null!;
	}

	public class ConfirmarReagendamentoDto
	{
		[Range(1, int.MaxValue, ErrorMessage = "Selecione uma equipe válida.")]
		public int EquipeID { get; set; }

		[Required(ErrorMessage = "A nova data e hora são obrigatórias.")]
		public DateTime NovaDataAgendamento { get; set; }
	}
}