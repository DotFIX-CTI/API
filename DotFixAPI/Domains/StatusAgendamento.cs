using System;
using System.Collections.Generic;

namespace DotFixAPI.Domains;

public partial class StatusAgendamento
{
    public int StatusAgendamentoID { get; set; }

    public string NomeStatus { get; set; } = null!;

    public virtual ICollection<Agendamento> Agendamento { get; set; } = new List<Agendamento>();
}
