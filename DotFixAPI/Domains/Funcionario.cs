using System;
using System.Collections.Generic;

namespace DotFixAPI.Domains;

public partial class Funcionario
{
    public int FuncionarioID { get; set; }

    public string Nome { get; set; } = null!;

    public string Email { get; set; } = null!;

    public byte[] Senha { get; set; } = null!;

    public byte[]? Imagem { get; set; }

    public int? EquipeID { get; set; }

    public int TipoFuncionarioID { get; set; }

    public virtual Equipe? Equipe { get; set; }

    public virtual TipoFuncionario TipoFuncionario { get; set; } = null!;
}
