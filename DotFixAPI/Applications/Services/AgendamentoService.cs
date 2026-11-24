using DotFixAPI.Domains;
using DotFixAPI.DTOs;
using DotFixAPI.Interfaces;
using System.Globalization;

namespace DotFixAPI.Applications.Services
{
    public class AgendamentoService
    {
        private readonly IAgendamentoRepository _repository;

        public AgendamentoService(IAgendamentoRepository repository)
        {
            _repository = repository;
        }
        
        // DTO
        private static LerAgendamentoDto MapearParaLerDto(Agendamento agendamento)
        {
            List<EquipeResumoDto> equipes = new();

            if (agendamento.Equipe != null)
            {
                equipes.Add(new EquipeResumoDto
                {
                    EquipeID = agendamento.Equipe.EquipeID,
                    NomeEquipe = agendamento.Equipe.NomeEquipe
                });
            }

            return new LerAgendamentoDto
            {
                AgendamentoID = agendamento.AgendamentoID,
                NomeCliente = agendamento.NomeCliente,
                EmailCliente = agendamento.EmailCliente,
                TelefoneCliente = agendamento.TelefoneCliente,
                NomeServico = agendamento.NomeServico,
                Descricao = agendamento.Descricao,
                CEP = agendamento.CEP,
                Logradouro = agendamento.Logradouro,
                Bairro = agendamento.Bairro,
                Cidade = agendamento.Cidade,
                Estado = agendamento.Estado,
                Complemento = agendamento.Complemento,
                Numero = agendamento.Numero,
                DataAgendamento = agendamento.DataAgendamento.ToString("yyyy-MM-ddTHH:mm:ss"),
                Latitude = agendamento.Latitude.ToString(CultureInfo.InvariantCulture),
                Longitude = agendamento.Longitude.ToString(CultureInfo.InvariantCulture),
                Equipe = equipes,
                StatusAgendamento = agendamento.StatusAgendamento is null
                    ? null!
                    : new StatusAgendamentoDto
                    {
                        StatusAgendamentoID = agendamento.StatusAgendamento.StatusAgendamentoID,
                        NomeStatus = agendamento.StatusAgendamento.NomeStatus
                    }
            };
        }

        // GET
        public async Task<List<LerAgendamentoDto>> ListarAsync(CancellationToken cancellationToken = default)
        {
            List<Agendamento> agendamentos = await _repository.ListarAsync(cancellationToken);
            return agendamentos.Select(MapearParaLerDto).ToList();
        }
    }
}