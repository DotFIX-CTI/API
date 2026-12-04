using DotFixAPI.Applications.Autenticacao;
using DotFixAPI.Applications.Configuracoes;
using DotFixAPI.Domains;
using DotFixAPI.DTOs;
using DotFixAPI.Exceptions;
using DotFixAPI.Interfaces;
using Google.Apis.Auth;
using Microsoft.Extensions.Options;

namespace DotFixAPI.Applications.Services
{
    public class AutenticacaoService
    {
        private readonly IFuncionarioRepository _repository;
        private readonly GeradorTokenJwt _tokenJwt;
        private readonly IOptions<GoogleSettings> _googleSettings;

        public AutenticacaoService(
            IFuncionarioRepository repository,
            GeradorTokenJwt tokenJwt,
            IOptions<GoogleSettings> googleSettings)
        {
            _repository = repository;
            _tokenJwt = tokenJwt;
            _googleSettings = googleSettings;
        }

        private static bool VerificarSenha(string senhaDigitada, byte[] senhaHashBanco)
        {
            if (senhaHashBanco is null || senhaHashBanco.Length == 0)
                return false;

            using var sha = System.Security.Cryptography.SHA256.Create();
            var hashDigitado = sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(senhaDigitada));

            return hashDigitado.SequenceEqual(senhaHashBanco);
        }

        public async Task<TokenDto> LoginAsync(AutenticacaoDto loginDto, CancellationToken cancellationToken = default)
        {
            Funcionario? funcionario = await _repository.ObterPorEmailAsync(loginDto.Email, cancellationToken);

            if (funcionario == null || !VerificarSenha(loginDto.Senha, funcionario.Senha))
            {
                throw new DomainException("E-mail ou senha inválidos.");
            }

            // Caso a gente coloque campo de ativo/inativo
            // if (!funcionario.Ativo)
            // {
            //     throw new DomainException("Funcionário está inativado.");
            // }

            var token = _tokenJwt.GerarToken(funcionario);

            return new TokenDto
            {
                Token = token,
                Usuario = FuncionarioService.LerDto(funcionario)
            };
        }

        public async Task<TokenDto> LoginComGoogleAsync(GoogleLoginDto googleDto, CancellationToken cancellationToken = default)
        {
            var clientId = _googleSettings.Value.ClientId;

            if (string.IsNullOrWhiteSpace(clientId))
            {
                throw new InvalidOperationException("Configuração 'Google:ClientId' não encontrada.");
            }

            GoogleJsonWebSignature.Payload payload;

            try
            {
                payload = await GoogleJsonWebSignature.ValidateAsync(googleDto.IdToken, new GoogleJsonWebSignature.ValidationSettings
                {
                    Audience = new[] { clientId }
                });
            }
            catch (InvalidJwtException)
            {
                throw new DomainException("Token do Google inválido ou expirado.");
            }

            if (!payload.EmailVerified || string.IsNullOrWhiteSpace(payload.Email))
            {
                throw new DomainException("Não foi possível validar o e-mail da conta Google.");
            }

            Funcionario? funcionario = await _repository.ObterPorEmailAsync(payload.Email, cancellationToken);

            if (funcionario == null)
            {
                throw new DomainException("Este e-mail não está cadastrado no sistema. Procure um administrador.");
            }

            var token = _tokenJwt.GerarToken(funcionario);

            return new TokenDto
            {
                Token = token,
                Usuario = FuncionarioService.LerDto(funcionario)
            };
        }
    }
}