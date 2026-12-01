using System;
using System.Collections.Generic;

namespace DotFixAPI.Domains;

public partial class Agendamento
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

    public DateTime DataAgendamento { get; set; }

    public decimal Latitude { get; set; }

    public decimal Longitude { get; set; }

    public string? JustificativaReagendamento { get; set; }

    public int EquipeID { get; set; }

    public int StatusAgendamentoID { get; set; }

    public virtual Equipe Equipe { get; set; } = null!;

    public virtual StatusAgendamento StatusAgendamento { get; set; } = null!;
}
