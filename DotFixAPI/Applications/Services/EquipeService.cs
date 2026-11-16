using DotFixAPI.Domains;
using DotFixAPI.DTOs.EquipeDto;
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

        public List<LerEquipeDto> Listar()
        {
            var equipes = _repository.Listar();
            return equipes.Select(e => MapearParaLerDto(e)).ToList();
        }

        public LerEquipeDto ObterPorId(int id)
        { 
            var equipe = _repository.ObterPorId(id);
            if (equipe == null)
            {
                throw new DomainException("Equipe não encontrada");
            }

            return MapearParaLerDto(equipe);
        }

        public LerEquipeDto Adicionar(CriarEquipeDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.NomeEquipe))
            {
                throw new DomainException("O nome da equipe é obrigatório");
            }

            var novaEquipe = new Equipe
            {
                NomeEquipe = dto.NomeEquipe,
                Latitude = -23.68395m,
                Longitude = -46.61802m,
                StatusEquipeID = dto.StatusEquipeID,
            };

            _repository.Adicionar(novaEquipe);

            var equipeCriada = _repository.ObterPorId(novaEquipe.EquipeID);
            return MapearParaLerDto(equipeCriada!);
        }

        public LerEquipeDto Atualizar(int id, AtualizarEquipeDto dto)
        {
            var equipe = _repository.ObterPorId(id);

            if (equipe == null)
            {
                throw new DomainException("Equipe não encontrada");
            }

            if (string.IsNullOrWhiteSpace(dto.NomeEquipe))
            {
                throw new DomainException("O nome da equipe é obrigatório");
            }

            equipe.NomeEquipe = dto.NomeEquipe;
            equipe.StatusEquipeID = dto.StatusEquipeID;

            _repository.Atualizar(equipe);

            var equipeAtualizada = _repository.ObterPorId(id);
            return MapearParaLerDto(equipeAtualizada!);
        }

        public void Deletar(int id)
        {
            var equipe = _repository.ObterPorId(id);

            if (equipe == null)
            {
                throw new DomainException("Equipe não encontrada");
            }

            if (equipe.Funcionario != null && equipe.Funcionario.Any())
            {
                throw new DomainException("Não é possível excluir uma equipe que possui funcionários vinculados");
            }

            _repository.Deletar(equipe);
        }

        private static LerEquipeDto MapearParaLerDto(Equipe equipe)
        {
            return new LerEquipeDto
            {
                EquipeID = equipe.EquipeID,
                NomeEquipe = equipe.NomeEquipe,
                Latitude = equipe.Latitude,
                Longitude = equipe.Longitude,
                StatusEquipeID = equipe.StatusEquipeID,
                NomeStatus = equipe.StatusEquipe?.NomeStatus,

                EnderecoAtual = "Rua Salgado de Castro, 46 - Centro (Sede)",

                Funcionarios = equipe.Funcionario != null
                    ? equipe.Funcionario.Select(f => new FuncionarioResumoDto
                    {
                        FunionarioID = f.FuncionarioID,
                        Nome = f.Nome,
                        Email = f.Email
                    }).ToList()
                    : new List<FuncionarioResumoDto>()



            };
        }
    }
}
