using DotFixAPI.Domains;

namespace DotFixAPI.Interfaces
{
    public interface IAgendamentoRepository
    {
        public List<Agendamento> Listar();
    }
}
