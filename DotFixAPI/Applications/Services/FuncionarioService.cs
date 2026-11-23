using DotFixAPI.Domains;
using DotFixAPI.DTOs;
using DotFixAPI.Exceptions;
using DotFixAPI.Interfaces;
using System.Security.Cryptography;
using System.Text;

namespace DotFixAPI.Applications.Services
{
    public class FuncionarioService
    {
        private readonly IFuncionarioRepository _repository;

        public FuncionarioService(IFuncionarioRepository repository)
        {
            _repository = repository;
        }

        // DTO
        private static LerFuncionarioDto LerDto(Funcionario funcionario)
        {
            return new LerFuncionarioDto
            {
                FuncionarioID = funcionario.FuncionarioID,
                Nome = funcionario.Nome,
                Email = funcionario.Email,
                ImgUrl = null,
                TipoFuncionario = funcionario.TipoFuncionario is null
                    ? null
                    : new TipoFuncionarioDto
                    {
                        TipoFuncionarioID = funcionario.TipoFuncionario.TipoFuncionarioID,
                        NomeTipo = funcionario.TipoFuncionario.NomeTipo
                    }
            };
        }

        // Validação de Email
        private static void ValidarEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            {
                throw new DomainException("Email inválido.");
            }
        }

        // Hash de Senha
        private static byte[] HashSenha(string senha)
        {
            if (string.IsNullOrWhiteSpace(senha))
            {
                throw new DomainException("Senha é obrigatória.");
            }

            byte[] bytes = Encoding.UTF8.GetBytes(senha);
            return SHA256.HashData(bytes);
        }

        // GET
        public async Task<List<LerFuncionarioDto>> ListarAsync(CancellationToken cancellationToken = default)
        {
            List<Funcionario> funcionarios = await _repository.ListarAsync(cancellationToken);
            return funcionarios.Select(LerDto).ToList();
        }

        // GET - ID
        public async Task<LerFuncionarioDto> ObterPorIdAsync(int id, CancellationToken cancellationToken = default)
        {
            Funcionario? funcionario = await _repository.ObterPorIdAsync(id, cancellationToken);
            if (funcionario == null)
            {
                throw new DomainException("Funcionário não existe.");
            }

            return LerDto(funcionario);
        }

        // POST
        public async Task<LerFuncionarioDto> AdicionarAsync(CriarFuncionarioDto funcionarioDto, CancellationToken cancellationToken = default)
        {
            ValidarEmail(funcionarioDto.Email);

            if (await _repository.EmailExisteAsync(funcionarioDto.Email, cancellationToken))
            {
                throw new DomainException("Já existe um funcionário com este e-mail.");
            }

            Funcionario funcionario = new Funcionario
            {
                Nome = funcionarioDto.Nome,
                Email = funcionarioDto.Email,
                Senha = HashSenha(funcionarioDto.Senha)
            };

            await _repository.AdicionarAsync(funcionario, cancellationToken);

            return LerDto(funcionario);
        }

        // PUT
        public async Task<LerFuncionarioDto> AtualizarAsync(int id, AtualizarFuncionarioDto funcionarioDto, CancellationToken cancellationToken = default)
        {
            Funcionario? funcionarioBanco = await _repository.ObterPorIdAsync(id, cancellationToken);
            if (funcionarioBanco == null)
            {
                throw new DomainException("Funcionário não encontrado.");
            }

            ValidarEmail(funcionarioDto.Email);

            Funcionario? funcionarioComMesmoEmail = await _repository.ObterPorEmailAsync(funcionarioDto.Email, cancellationToken);
            if (funcionarioComMesmoEmail != null && funcionarioComMesmoEmail.FuncionarioID != id)
            {
                throw new DomainException("Já existe um funcionário com este e-mail.");
            }

            funcionarioBanco.Nome = funcionarioDto.Nome;
            funcionarioBanco.Email = funcionarioDto.Email;

            await _repository.AtualizarAsync(funcionarioBanco, cancellationToken);

            return LerDto(funcionarioBanco);
        }

        // PATCH
        public async Task AtualizarSenhaAsync(int id, AtualizarSenhaDto dto, CancellationToken cancellationToken = default)
        {
            Funcionario? funcionario = await _repository.ObterPorIdAsync(id, cancellationToken);
            if (funcionario == null)
            {
                throw new DomainException("Funcionário não encontrado.");
            }

            byte[] senhaHash = HashSenha(dto.Senha);
            await _repository.AtualizarSenhaAsync(id, senhaHash, cancellationToken);
        }

        // DELETE
        public async Task DeletarAsync(int id, CancellationToken cancellationToken = default)
        {
            Funcionario? funcionario = await _repository.ObterPorIdAsync(id, cancellationToken);
            if (funcionario == null)
            {
                throw new DomainException("Funcionário não encontrado.");
            }

            await _repository.RemoverAsync(id, cancellationToken);
        }
    }
}