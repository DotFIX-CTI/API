using DotFixAPI.Domains;
using DotFixAPI.DTOs;
using DotFixAPI.Exceptions;
using DotFixAPI.Interfaces;

namespace DotFixAPI.Applications.Services
{
    public class EquipeService
    {
        private readonly IEquipeRepository _repository;

        public EquipeService(IEquipeRepository repository)
        {
            _repository = repository;
        }

        // DTO
        private static LerEquipeDto MapearParaLerDto(Equipe equipe)
        {
            return new LerEquipeDto
            {
                EquipeID = equipe.EquipeID,
                NomeEquipe = equipe.NomeEquipe,
                Latitude = equipe.Latitude,
                Longitude = equipe.Longitude,
                EnderecoAtual = "Rua Salgado de Castro, 46 - Centro (Sede)",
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
                            ? $"/api/Funcionario/{f.FuncionarioID}/imagem"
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
            {
                throw new DomainException("Equipe não encontrada");
            }

            return MapearParaLerDto(equipe);
        }

        // POST
        public async Task<LerEquipeDto> AdicionarAsync(CriarEquipeDto dto, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(dto.NomeEquipe))
            {
                throw new DomainException("O nome da equipe é obrigatório");
            }

            // Se quiser usar as coordenadas do DTO quando informadas, ajuste conforme sua regra
            var novaEquipe = new Equipe
            {
                NomeEquipe = dto.NomeEquipe,
                Latitude = dto.Latitude != 0 ? dto.Latitude : -23.68395m,
                Longitude = dto.Longitude != 0 ? dto.Longitude : -46.61802m,
                StatusEquipeID = dto.StatusEquipeID
            };

            await _repository.AdicionarAsync(novaEquipe, cancellationToken);

            Equipe? equipeCriada = await _repository.ObterPorIdAsync(novaEquipe.EquipeID, cancellationToken);
            return MapearParaLerDto(equipeCriada!);
        }

        // PUT
        public async Task<LerEquipeDto> AtualizarAsync(int id, AtualizarEquipeDto dto, CancellationToken cancellationToken = default)
        {
            Equipe? equipe = await _repository.ObterPorIdAsync(id, cancellationToken);
            if (equipe == null)
            {
                throw new DomainException("Equipe não encontrada");
            }

            if (string.IsNullOrWhiteSpace(dto.NomeEquipe))
            {
                throw new DomainException("O nome da equipe é obrigatório");
            }

            equipe.NomeEquipe = dto.NomeEquipe;
            equipe.Latitude = dto.Latitude;
            equipe.Longitude = dto.Longitude;
            equipe.StatusEquipeID = dto.StatusEquipeID;

            await _repository.AtualizarAsync(equipe, cancellationToken);

            Equipe? equipeAtualizada = await _repository.ObterPorIdAsync(id, cancellationToken);
            return MapearParaLerDto(equipeAtualizada!);
        }

        // DELETE
        public async Task DeletarAsync(int id, CancellationToken cancellationToken = default)
        {
            Equipe? equipe = await _repository.ObterPorIdAsync(id, cancellationToken);
            if (equipe == null)
            {
                throw new DomainException("Equipe não encontrada");
            }

            if (equipe.Funcionario != null && equipe.Funcionario.Any())
            {
                throw new DomainException("Não é possível excluir uma equipe que possui funcionários vinculados");
            }

            await _repository.DeletarAsync(equipe, cancellationToken);
        }
    }
}