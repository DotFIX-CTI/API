namespace DotFixAPI.DTOs
{
    public class AutenticacaoDto
    {
        public string Email { get; set; } = null!;
        public string Senha { get; set; } = null!;
    }

    public class GoogleLoginDto
    {
        public string IdToken { get; set; } = null!;
    }

    public class TokenDto
    {
        public string Token { get; set; } = null!;
        public LerFuncionarioDto? Usuario { get; set; }
    }
}
