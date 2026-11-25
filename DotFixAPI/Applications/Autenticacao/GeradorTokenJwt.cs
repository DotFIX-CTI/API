using DotFixAPI.Domains;
using DotFixAPI.Exceptions;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace DotFixAPI.Applications.Autenticacao
{
    public class GeradorTokenJwt
    {
        private readonly IConfiguration _config;

        public GeradorTokenJwt(IConfiguration config)
        {
            _config = config;
        }

        public string GerarToken(Funcionario funcionario)
        {
            var chave = _config["Jwt:Key"]
                ?? throw new InvalidOperationException("Configuração 'Jwt:Key' não encontrada.");

            var issuer = _config["Jwt:Issuer"]
                ?? throw new InvalidOperationException("Configuração 'Jwt:Issuer' não encontrada.");

            var audience = _config["Jwt:Audience"]
                ?? throw new InvalidOperationException("Configuração 'Jwt:Audience' não encontrada.");

            if (!int.TryParse(_config["Jwt:ExpiraEmMinutos"], out var expiraEmMinutos) || expiraEmMinutos <= 0)
            {
                throw new InvalidOperationException("Configuração 'Jwt:ExpiraEmMinutos' inválida.");
            }

            var keyBytes = Encoding.UTF8.GetBytes(chave);

            if (keyBytes.Length < 32)
            {
                throw new DomainException("Jwt: Key precisa ter pelo menos 32 caracteres (256 bits).");
            }

            var securityKey = new SymmetricSecurityKey(keyBytes);

            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var role = funcionario.TipoFuncionario?.NomeTipo
                ??  funcionario.TipoFuncionarioID.ToString();

            var claims = new List<Claim>
           {
               new Claim(ClaimTypes.NameIdentifier, funcionario.FuncionarioID.ToString()),
               new Claim(ClaimTypes.Name, funcionario.Nome),
               new Claim(ClaimTypes.Email, funcionario.Email),
               new Claim(ClaimTypes.Role, role),
               new Claim(JwtRegisteredClaimNames.Sub, funcionario.FuncionarioID.ToString()),
           };

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expiraEmMinutos),
                signingCredentials: credentials
            );


            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}