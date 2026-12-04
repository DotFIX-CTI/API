using System.ComponentModel.DataAnnotations;

namespace DotFixAPI.DTOs
{
    // POST - solicitar código de recuperação
    public class EsqueciSenhaDto
    {
        [Required(ErrorMessage = "E-mail é obrigatório!")]
        [MaxLength(150, ErrorMessage = "É permitido no máximo 150 caracteres.")]
        [EmailAddress(ErrorMessage = "E-mail inválido!")]
        public string Email { get; set; } = null!;
    }

    // POST - redefinir senha com o código recebido
    public class RedefinirSenhaDto
    {
        [Required(ErrorMessage = "E-mail é obrigatório!")]
        [MaxLength(150, ErrorMessage = "É permitido no máximo 150 caracteres.")]
        [EmailAddress(ErrorMessage = "E-mail inválido!")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Código é obrigatório!")]
        [StringLength(6, MinimumLength = 6, ErrorMessage = "O código deve ter 6 dígitos.")]
        public string Codigo { get; set; } = null!;

        [Required(ErrorMessage = "Senha é obrigatória!")]
        [StringLength(32, MinimumLength = 6, ErrorMessage = "A senha deve ter entre 6 e 32 caracteres.")]
        public string NovaSenha { get; set; } = null!;
    }
}
