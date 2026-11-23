using DotFixAPI.Domains;

namespace DotFixAPI.Interfaces
{
    public interface IFuncionarioRepository
    {
        // Validações
        Task<bool> NomeExisteAsync(string nome, CancellationToken cancellationToken = default);
        Task<bool> EmailExisteAsync(string email, CancellationToken cancellationToken = default);

        // GET
        Task<List<Funcionario>> ListarAsync(CancellationToken cancellationToken = default);

        // GET - ID
        Task<Funcionario?> ObterPorIdAsync(int id, CancellationToken cancellationToken = default);

        // GET - Nome
        Task<Funcionario?> ObterPorNomeAsync(string nome, CancellationToken cancellationToken = default);

        // GET - Email
        Task<Funcionario?> ObterPorEmailAsync(string email, CancellationToken cancellationToken = default);

        // GET - Imagem
        Task<byte[]?> ObterImgAsync(int id, CancellationToken cancellationToken = default);

        // POST
        Task AdicionarAsync(Funcionario funcionario, CancellationToken cancellationToken = default);

        // PUT
        Task AtualizarAsync(Funcionario funcionario, CancellationToken cancellationToken = default);

        // PATCH
        Task AtualizarSenhaAsync(int id, byte[] senha, CancellationToken cancellationToken = default);

        // DELETE
        Task RemoverAsync(int id, CancellationToken cancellationToken = default);
    }
}