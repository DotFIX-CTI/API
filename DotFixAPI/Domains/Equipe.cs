using System;
using System.Collections.Generic;

namespace DotFixAPI.Domains;

public partial class Equipe
{
    public int EquipeID { get; set; }

    public string NomeEquipe { get; set; } = null!;

    public decimal Latitude { get; set; }

    public decimal Longitude { get; set; }

    public byte[]? Imagem { get; set; }

    public int StatusEquipeID { get; set; }

    public virtual ICollection<Agendamento> Agendamento { get; set; } = new List<Agendamento>();

    public virtual ICollection<Funcionario> Funcionario { get; set; } = new List<Funcionario>();

    public virtual StatusEquipe StatusEquipe { get; set; } = null!;
}
