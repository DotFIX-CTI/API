namespace DotFixAPI.DTOs
{
    // GET
    public class LerAgendamentoDto
    {
        public int AgendamentoID { get; set; }
        public string NomeCliente { get; set; }
        public string EmailCliente { get; set; }
        public string TelefoneCliente { get; set; }
        public string NomeServico { get; set; }
        public string Descricao { get; set; }
        public string CEP { get; set; }
        public string Logradouro { get; set; }
        public string Bairro { get; set; }
        public string Cidade { get; set; }
        public string Estado { get; set; }
        public string Complemento { get; set; }
        public string Numero { get; set; }
        public string DataAgendamento { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public List<EquipeResumoDto> Equipe { get; set; } = new();
        public StatusAgendamentoDto StatusAgendamento { get; set; }
    }

    // Equipe
    public class EquipeResumoDto
    {
        public int EquipeID { get; set; }
        public string NomeEquipe { get; set; } = null!;
    }

    // Status Agendamento
    public class StatusAgendamentoDto
    {
        public int StatusAgendamentoID { get; set; }
        public string NomeStatus { get; set; } = null!;
    }
}
