using System;
using System.Collections.Generic;

namespace DotFixAPI.Domains;

public partial class StatusEquipe
{
    public int StatusEquipeID { get; set; }

    public string NomeStatus { get; set; } = null!;

    public virtual ICollection<Equipe> Equipe { get; set; } = new List<Equipe>();
}
