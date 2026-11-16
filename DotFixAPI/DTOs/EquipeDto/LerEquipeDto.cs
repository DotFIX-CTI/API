namespace DotFixAPI.DTOs.EquipeDto
{
    public class LerEquipeDto
    {
        public int EquipeID { get; set; }
		public string NomeEquipe { get; set; } = null!;
		public decimal Latitude { get; set; }
		public decimal Longitude { get; set; }
		public int StatusEquipeID { get; set; }
		public string? NomeStatus { get; set; }
		public string? EnderecoAtual { get; set; }
		public List<FuncionarioResumoDto> Funcionarios { get; set; } = new();
	}

	public class FuncionarioResumoDto
	{ 
		public int FunionarioID { get; set; }
		public string Nome { get; set; } = null!;
		public string Email { get; set; } = null!;
	}
}
