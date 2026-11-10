using System;
using System.Collections.Generic;

namespace DotFixAPI.Domains;

public partial class SedeDaEmpresa
{
    public int SedeDaEmpresaID { get; set; }

    public string CEP { get; set; } = null!;

    public string Numero { get; set; } = null!;

    public string Logradouro { get; set; } = null!;

    public string Bairro { get; set; } = null!;

    public string Cidade { get; set; } = null!;

    public string Estado { get; set; } = null!;

    public decimal Latitude { get; set; }

    public decimal Longitude { get; set; }
}
