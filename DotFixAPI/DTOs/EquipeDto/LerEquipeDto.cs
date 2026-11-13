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
		public string? NomeFuncionario { get; set; }
		public string? EmailFuncionario { get; set; }
	}
}
