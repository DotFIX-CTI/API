using DotFixAPI.Domains;
using DotFixAPI.DTOs;
using DotFixAPI.Exceptions;
using DotFixAPI.Interfaces;
using DotFixAPI.Applications.Conversao;

namespace DotFixAPI.Applications.Services
{
    public class EquipeService
    {
        // CONSTRUTORES
        private readonly IEquipeRepository _repository;
        private readonly IAvatarService _avatarService;
        private const string ENDERECO_SEDE = "Rua Salgado de Castro, 46 - Centro (Sede)";

        public EquipeService(IEquipeRepository repository, IAvatarService avatarService)
        {
            _repository = repository;
            _avatarService = avatarService;
        }

        // DTO
        private static LerEquipeDto MapearParaLerDto(Equipe equipe)
        {
            var ultimoConcluidoHoje = equipe.Agendamento?
                .Where(a => a.DataAgendamento.Date == DateTime.Today
                         && a.StatusAgendamento != null
                         && (a.StatusAgendamento.NomeStatus.ToLower() == "concluído"
                          || a.StatusAgendamento.NomeStatus.ToLower() == "concluido"))
                .OrderByDescending(a => a.DataAgendamento)
                .FirstOrDefault();

            string enderecoAtual;

            if (ultimoConcluidoHoje != null)
            {
                string numero = !string.IsNullOrWhiteSpace(ultimoConcluidoHoje.Numero)
                    ? $", {ultimoConcluidoHoje.Numero}"
                    : "";
                string complemento = !string.IsNullOrWhiteSpace(ultimoConcluidoHoje.Complemento)
                    ? $" - {ultimoConcluidoHoje.Complemento}"
                    : "";

                enderecoAtual = $"{ultimoConcluidoHoje.Logradouro}{numero}{complemento} - {ultimoConcluidoHoje.Bairro}";
            }
            else
            {
                enderecoAtual = ENDERECO_SEDE;
            }

            return new LerEquipeDto
            {
                EquipeID = equipe.EquipeID,
                NomeEquipe = equipe.NomeEquipe,
                ImgUrl = equipe.Imagem != null && equipe.Imagem.Length > 0
                    ? $"/api/Equipe/imagem/{equipe.EquipeID}"
                    : null,
                EnderecoAtual = enderecoAtual,
                StatusEquipe = equipe.StatusEquipe is null
                    ? null
                    : new StatusEquipeDto
                    {
                        StatusEquipeID = equipe.StatusEquipe.StatusEquipeID,
                        NomeStatus = equipe.StatusEquipe.NomeStatus
                    },
                Funcionarios = equipe.Funcionario?
                    .Select(f => new FuncionarioResumoDto
                    {
                        FuncionarioID = f.FuncionarioID,
                        Nome = f.Nome,
                        Email = f.Email,
                        ImgUrl = f.Imagem != null && f.Imagem.Length > 0
                            ? $"/api/Funcionario/imagem/{f.FuncionarioID}"
                            : null,
                        TipoFuncionario = f.TipoFuncionario is null
                            ? null
                            : new TipoFuncionarioDto
                            {
                                TipoFuncionarioID = f.TipoFuncionario.TipoFuncionarioID,
                                NomeTipo = f.TipoFuncionario.NomeTipo
                            }
                    })
                    .ToList() ?? new List<FuncionarioResumoDto>()
            };
        }

        // GET
        public async Task<List<LerEquipeDto>> ListarAsync(CancellationToken cancellationToken = default)
        {
            List<Equipe> equipes = await _repository.ListarAsync(cancellationToken);
            return equipes.Select(MapearParaLerDto).ToList();
        }

        // GET - ID
        public async Task<LerEquipeDto> ObterPorIdAsync(int id, CancellationToken cancellationToken = default)
        {
            Equipe? equipe = await _repository.ObterPorIdAsync(id, cancellationToken);
            if (equipe == null)
                throw new DomainException("Equipe não encontrada");

            return MapearParaLerDto(equipe);
        }

        // GET - Imagem por ID
        public async Task<byte[]> ObterImagemAsync(int id, CancellationToken cancellationToken = default)
        {
            byte[]? imagem = await _repository.ObterImgAsync(id, cancellationToken);
            if (imagem == null || imagem.Length == 0)
                throw new DomainException("Equipe não possui imagem cadastrada.");

            return imagem;
        }

        // POST
        public async Task<LerEquipeDto> AdicionarAsync(CriarEquipeDto dto, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(dto.NomeEquipe))
                throw new DomainException("O nome da equipe é obrigatório");

            var idsDistintos = dto.FuncionariosIds?.Distinct().ToList() ?? new List<int>();
            if (idsDistintos.Count < 2)
                throw new DomainException("Selecione pelo menos 2 funcionários diferentes.");

            var funcionariosEncontrados = await _repository.ObterFuncionariosPorIdsAsync(idsDistintos, cancellationToken);
            if (funcionariosEncontrados.Count != idsDistintos.Count)
                throw new DomainException("Um ou mais funcionários informados não existem.");

            if (funcionariosEncontrados.Any(f => f.EquipeID != null))
                throw new DomainException("Um ou mais funcionários já pertencem a outra equipe.");

            byte[] imagemBytes = await ResolucaoImagemHelper.ResolverImagemAsync(
                fotoEnviada: dto.Img,
                imagemAtual: null,
                removerImagem: false,
                textoFallback: dto.NomeEquipe,
                avatarService: _avatarService,
                cancellationToken: cancellationToken);

            var novaEquipe = new Equipe
            {
                NomeEquipe = dto.NomeEquipe,
                StatusEquipeID = dto.StatusEquipeID,
                Imagem = imagemBytes
            };

            await _repository.AdicionarAsync(novaEquipe, idsDistintos, cancellationToken);

            Equipe? equipeCriada = await _repository.ObterPorIdAsync(novaEquipe.EquipeID, cancellationToken);
            return MapearParaLerDto(equipeCriada!);
        }

        // PUT
        public async Task<LerEquipeDto> AtualizarAsync(int id, AtualizarEquipeDto dto, CancellationToken cancellationToken = default)
        {
            Equipe? equipe = await _repository.ObterPorIdAsync(id, cancellationToken);
            if (equipe == null)
                throw new DomainException("Equipe não encontrada");

            if (string.IsNullOrWhiteSpace(dto.NomeEquipe))
                throw new DomainException("O nome da equipe é obrigatório");

            if (dto.FuncionariosIds != null)
            {
                var idsDistintos = dto.FuncionariosIds.Distinct().ToList();
                if (idsDistintos.Count < 2)
                    throw new DomainException("Selecione pelo menos 2 funcionários diferentes.");

                var funcionariosEncontrados = await _repository.ObterFuncionariosPorIdsAsync(idsDistintos, cancellationToken);
                if (funcionariosEncontrados.Count != idsDistintos.Count)
                    throw new DomainException("Um ou mais funcionários informados não existem.");

                if (funcionariosEncontrados.Any(f => f.EquipeID != null && f.EquipeID != id))
                    throw new DomainException("Um ou mais funcionários já pertencem a outra equipe.");
            }

            equipe.NomeEquipe = dto.NomeEquipe;
            equipe.StatusEquipeID = dto.StatusEquipeID;
            equipe.Imagem = await ResolucaoImagemHelper.ResolverImagemAsync(
                fotoEnviada: dto.Img,
                imagemAtual: equipe.Imagem,
                removerImagem: dto.RemoverImagem,
                textoFallback: equipe.NomeEquipe,
                avatarService: _avatarService,
                cancellationToken: cancellationToken);

            await _repository.AtualizarAsync(equipe, dto.FuncionariosIds, cancellationToken);

            Equipe? equipeAtualizada = await _repository.ObterPorIdAsync(id, cancellationToken);
            return MapearParaLerDto(equipeAtualizada!);
        }

        // DELETE
        public async Task DeletarAsync(int id, CancellationToken cancellationToken = default)
        {
            Equipe? equipe = await _repository.ObterPorIdAsync(id, cancellationToken);
            if (equipe == null)
                throw new DomainException("Equipe não encontrada");

            if (equipe.Funcionario != null && equipe.Funcionario.Any())
                throw new DomainException("Não é possível excluir uma equipe que possui funcionários vinculados");

            await _repository.DeletarAsync(equipe, cancellationToken);
        }
    }
}