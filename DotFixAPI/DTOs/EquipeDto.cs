using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace DotFixAPI.DTOs
{
    // GET
    public class LerEquipeDto
    {
        public int EquipeID { get; set; }
        public string NomeEquipe { get; set; } = null!;
        public string? ImgUrl { get; set; }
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

        [Range(1, int.MaxValue, ErrorMessage = "Status da equipe inválido.")]
        public int StatusEquipeID { get; set; }

        [Required(ErrorMessage = "Informe os funcionários da equipe.")]
        [MinLength(2, ErrorMessage = "Selecione pelo menos 2 funcionários.")]
        public List<int> FuncionariosIds { get; set; } = new();

        public IFormFile? Img { get; set; }
    }

    // PUT
    public class AtualizarEquipeDto
    {
        [Required(ErrorMessage = "O nome da equipe é obrigatório!")]
        [StringLength(100, ErrorMessage = "É permitido no máximo 100 caracteres.")]
        public string NomeEquipe { get; set; } = null!;

        [Range(1, int.MaxValue, ErrorMessage = "Status da equipe inválido.")]
        public int StatusEquipeID { get; set; }

        public List<int>? FuncionariosIds { get; set; }
        public IFormFile? Img { get; set; }
        public bool RemoverImagem { get; set; } = false;
    }
}