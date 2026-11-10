using System;
using System.Collections.Generic;

namespace DotFixAPI.Domains;

public partial class TipoFuncionario
{
    public int TipoFuncionarioID { get; set; }

    public string NomeTipo { get; set; } = null!;

    public virtual ICollection<Funcionario> Funcionario { get; set; } = new List<Funcionario>();
}
