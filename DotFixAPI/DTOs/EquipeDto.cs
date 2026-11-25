using System.ComponentModel.DataAnnotations;

namespace DotFixAPI.DTOs
{
    // GET
    public class LerEquipeDto
    {
        public int EquipeID { get; set; }
        public string NomeEquipe { get; set; } = null!;
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public string? EnderecoAtual { get; set; }
        public StatusEquipeDto? StatusEquipe { get; set; }
        public List<FuncionarioResumoDto> Funcionarios { get; set; } = new();
    }

    // Status Equipe
    public class StatusEquipeDto
    {
        public int StatusEquipeID { get; set; }
        public string? NomeStatus { get; set; }
    }

    // Funcionário
    public class FuncionarioResumoDto
    {
        public int FuncionarioID { get; set; }
        public string Nome { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? ImgUrl { get; set; }
        public TipoFuncionarioDto? TipoFuncionario { get; set; }
    }

    // POST    
    public class CriarEquipeDto
    {
        [Required(ErrorMessage = "O nome da equipe é obrigatório!")]
        [StringLength(100, ErrorMessage = "É permitido no máximo 100 caracteres.")]
        public string NomeEquipe { get; set; } = null!;

        [Range(-90, 90, ErrorMessage = "Latitude inválida.")]
        public decimal Latitude { get; set; }

        [Range(-180, 180, ErrorMessage = "Longitude inválida.")]
        public decimal Longitude { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Status da equipe inválido.")]
        public int StatusEquipeID { get; set; }
    }

    // PUT
    public class AtualizarEquipeDto
    {
        [Required(ErrorMessage = "O nome da equipe é obrigatório!")]
        [StringLength(100, ErrorMessage = "É permitido no máximo 100 caracteres.")]
        public string NomeEquipe { get; set; } = null!;

        [Range(-90, 90, ErrorMessage = "Latitude inválida.")]
        public decimal Latitude { get; set; }

        [Range(-180, 180, ErrorMessage = "Longitude inválida.")]
        public decimal Longitude { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Status da equipe inválido.")]
        public int StatusEquipeID { get; set; }
    }
}