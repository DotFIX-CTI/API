using DotFixAPI.Domains;
using DotFixAPI.DTOs;
using DotFixAPI.Exceptions;
using DotFixAPI.Interfaces;
using DotFixAPI.Applications.Conversao;
using System.Security.Cryptography;
using System.Text;

namespace DotFixAPI.Applications.Services
{
    public class FuncionarioService
    {
        private readonly IFuncionarioRepository _repository;
        private readonly IAvatarService _avatarService;

        public FuncionarioService(IFuncionarioRepository repository, IAvatarService avatarService)
        {
            _repository = repository;
            _avatarService = avatarService;
        }

        // Tipo de Funcionário Padrão = Técnico (1)
        private const int TipoFuncionarioPadraoId = 1;

        // DTO
        public static LerFuncionarioDto LerDto(Funcionario funcionario)
        {
            return new LerFuncionarioDto
            {
                FuncionarioID = funcionario.FuncionarioID,
                Nome = funcionario.Nome,
                Email = funcionario.Email,
                ImgUrl = funcionario.Imagem != null && funcionario.Imagem.Length > 0
                    ? $"/api/Funcionario/imagem/{funcionario.FuncionarioID}"
                    : null,
                EquipeID = funcionario.EquipeID,
                Equipe = funcionario.Equipe is null
                    ? null
                    : new EquipeResumoDto
                    {
                        EquipeID = funcionario.Equipe.EquipeID,
                        NomeEquipe = funcionario.Equipe.NomeEquipe
                    },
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

            byte[] imagemBytes = await ResolucaoImagemHelper.ResolverImagemAsync(
                fotoEnviada: funcionarioDto.Img,
                imagemAtual: null,
                removerImagem: false,
                textoFallback: funcionarioDto.Nome,
                avatarService: _avatarService,
                cancellationToken: cancellationToken);

            Funcionario funcionario = new Funcionario
            {
                Nome = funcionarioDto.Nome,
                Email = funcionarioDto.Email,
                Senha = HashSenha(funcionarioDto.Senha),
                Imagem = imagemBytes,
                TipoFuncionarioID = funcionarioDto.TipoFuncionarioID ?? TipoFuncionarioPadraoId,
                EquipeID = funcionarioDto.EquipeID
            };

            await _repository.AdicionarAsync(funcionario, cancellationToken);

            Funcionario? funcionarioCriado = await _repository.ObterPorIdAsync(funcionario.FuncionarioID, cancellationToken);

            return LerDto(funcionarioCriado ?? funcionario);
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

            if (funcionarioDto.TipoFuncionarioID.HasValue && funcionarioDto.TipoFuncionarioID.Value > 0)
            {
                funcionarioBanco.TipoFuncionarioID = funcionarioDto.TipoFuncionarioID.Value;
            }

            if (funcionarioDto.EquipeID.HasValue)
            {
                funcionarioBanco.EquipeID = funcionarioDto.EquipeID.Value > 0 ? funcionarioDto.EquipeID.Value : null;
            }

            funcionarioBanco.Imagem = await ResolucaoImagemHelper.ResolverImagemAsync(
                fotoEnviada: funcionarioDto.Img,
                imagemAtual: funcionarioBanco.Imagem,
                removerImagem: funcionarioDto.RemoverImagem,
                textoFallback: funcionarioBanco.Nome,
                avatarService: _avatarService,
                cancellationToken: cancellationToken);

            await _repository.AtualizarAsync(funcionarioBanco, cancellationToken);

            Funcionario? funcionarioAtualizado = await _repository.ObterPorIdAsync(id, cancellationToken);
            return LerDto(funcionarioAtualizado ?? funcionarioBanco);
        }

        // GET - Imagem
        public async Task<byte[]> ObterImagemAsync(int id, CancellationToken cancellationToken = default)
        {
            byte[]? imagem = await _repository.ObterImgAsync(id, cancellationToken);
            if (imagem == null || imagem.Length == 0)
            {
                throw new DomainException("Funcionário não possui imagem cadastrada.");
            }

            return imagem;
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