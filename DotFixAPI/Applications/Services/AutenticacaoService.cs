using DotFixAPI.Applications.Autenticacao;
using DotFixAPI.Domains;
using DotFixAPI.DTOs;
using DotFixAPI.Exceptions;
using DotFixAPI.Interfaces;
using Google.Apis.Auth;

namespace DotFixAPI.Applications.Services
{
    public class AutenticacaoService
    {
        private readonly IFuncionarioRepository _repository;
        private readonly GeradorTokenJwt _tokenJwt;
        private readonly IConfiguration _config;

        public AutenticacaoService(IFuncionarioRepository repository, GeradorTokenJwt tokenJwt, IConfiguration config)
        {
            _repository = repository;
            _tokenJwt = tokenJwt;
            _config = config;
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

        public async Task<TokenDto> LoginComGoogleAsync(GoogleLoginDto loginDto, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(loginDto.IdToken))
                throw new DomainException("Token do Google não informado.");

            var clientId = _config["Google:ClientId"];
            if (string.IsNullOrWhiteSpace(clientId))
                throw new DomainException("Login com Google não configurado no servidor.");

            GoogleJsonWebSignature.Payload payload;

            try
            {
                payload = await GoogleJsonWebSignature.ValidateAsync(
                    loginDto.IdToken,
                    new GoogleJsonWebSignature.ValidationSettings
                    {
                        Audience = new[] { clientId }
                    });
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception)
            {
                throw new DomainException("Token do Google inválido ou expirado.");
            }

            if (string.IsNullOrWhiteSpace(payload.Email) || !payload.EmailVerified)
                throw new DomainException("A conta Google não possui e-mail verificado.");

            Funcionario? funcionario = await _repository.ObterPorEmailAsync(payload.Email, cancellationToken);

            if (funcionario == null)
                throw new DomainException("E-mail não cadastrado. Solicite o cadastro ao administrador.");

            var token = _tokenJwt.GerarToken(funcionario);

            return new TokenDto
            {
                Token = token,
                Usuario = FuncionarioService.LerDto(funcionario)
            };
        }
    }
}