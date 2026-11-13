namespace DotFixAPI.DTOs.EquipeDto
{
    public class CriarEquipeDto
    {
        public string NomeEquipe { get; set; } = null!;
		public decimal Latitude { get; set; }
		public decimal Longitude { get; set; }
		public int StatusEquipeID { get; set; }
	}
}
