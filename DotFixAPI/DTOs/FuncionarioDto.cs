using System.ComponentModel.DataAnnotations;

namespace DotFixAPI.DTOs
{
    // GET
    public class LerFuncionarioDto
    {
        public int FuncionarioID { get; set; }
        public string Nome { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? ImgUrl { get; set; }
        public int? EquipeID { get; set; }
        public EquipeResumoDto? Equipe { get; set; }
        public TipoFuncionarioDto? TipoFuncionario { get; set; }
    }

    // Tipo Funcionário
    public class TipoFuncionarioDto
    {
        public int TipoFuncionarioID { get; set; }
        public string NomeTipo { get; set; } = null!;
    }

    // POST
    public class CriarFuncionarioDto
    {
        [Required(ErrorMessage = "Nome é obrigatório!")]
        [MaxLength(100, ErrorMessage = "É permitido no máximo 100 caracteres.")]
        public string Nome { get; set; } = null!;

        [Required(ErrorMessage = "E-mail é obrigatório!")]
        [MaxLength(150, ErrorMessage = "É permitido no máximo 150 caracteres.")]
        [EmailAddress(ErrorMessage = "E-mail inválido!")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Senha é obrigatória!")]
        [StringLength(32, MinimumLength = 6, ErrorMessage = "A senha deve ter entre 6 e 32 caracteres.")]
        public string Senha { get; set; } = null!;

        public int? EquipeID { get; set; }
        public int? TipoFuncionarioID { get; set; }

        public IFormFile? Img { get; set; }
    }

    // PUT
    public class AtualizarFuncionarioDto
    {
        [Required(ErrorMessage = "Nome é obrigatório!")]
        [MaxLength(100, ErrorMessage = "É permitido no máximo 100 caracteres.")]
        public string Nome { get; set; } = null!;

        [Required(ErrorMessage = "E-mail é obrigatório!")]
        [MaxLength(150, ErrorMessage = "É permitido no máximo 150 caracteres.")]
        [EmailAddress(ErrorMessage = "E-mail inválido!")]
        public string Email { get; set; } = null!;

        public int? EquipeID { get; set; }
        public int? TipoFuncionarioID { get; set; }

        public string? ImgUrl { get; set; }
        public IFormFile? Img { get; set; }
        public bool RemoverImagem { get; set; } = false;
    }

    // PATCH
    public class AtualizarSenhaDto
    {
        [Required(ErrorMessage = "Senha é obrigatória!")]
        [StringLength(32, MinimumLength = 6, ErrorMessage = "A senha deve ter entre 6 e 32 caracteres.")]
        public string Senha { get; set; } = null!;
    }
}