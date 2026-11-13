using DotFixAPI.Domains;

namespace DotFixAPI.Interfaces
{
    public interface IEquipeRepository
    {
        void Adicionar(Equipe equipe);
        void Atualizar(Equipe equipe);
        void Deletar(Equipe equipe);
        public List<Equipe> Listar();
        Equipe? ObterPorId(int id);
    }
}
