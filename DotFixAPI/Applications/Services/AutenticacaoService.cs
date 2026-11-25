using DotFixAPI.Applications.Autenticacao;
using DotFixAPI.Domains;
using DotFixAPI.DTOs;
using DotFixAPI.Exceptions;
using DotFixAPI.Interfaces;

namespace DotFixAPI.Applications.Services
{
    public class AutenticacaoService
    {
        private readonly IFuncionarioRepository _repository;
        private readonly GeradorTokenJwt _tokenJwt;

        public AutenticacaoService(IFuncionarioRepository repository, GeradorTokenJwt tokenJwt)
        {
            _repository = repository;
            _tokenJwt = tokenJwt;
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
    }
}