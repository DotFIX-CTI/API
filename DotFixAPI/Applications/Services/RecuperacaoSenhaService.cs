using System.Security.Cryptography;
using System.Text;
using DotFixAPI.Domains;
using DotFixAPI.DTOs;
using DotFixAPI.Exceptions;
using DotFixAPI.Interfaces;

namespace DotFixAPI.Applications.Services
{
    public class RecuperacaoSenhaService
    {
        // Tempo de validade do código enviado por e-mail
        private const int CodigoValidadeMinutos = 15;

        private readonly IFuncionarioRepository _funcionarioRepository;
        private readonly ICodigoRecuperacaoRepository _codigoRepository;
        private readonly IEmailService _emailService;
        private readonly ILogger<RecuperacaoSenhaService> _logger;

        public RecuperacaoSenhaService(
            IFuncionarioRepository funcionarioRepository,
            ICodigoRecuperacaoRepository codigoRepository,
            IEmailService emailService,
            ILogger<RecuperacaoSenhaService> logger)
        {
            _funcionarioRepository = funcionarioRepository;
            _codigoRepository = codigoRepository;
            _emailService = emailService;
            _logger = logger;
        }

        private static string GerarCodigo()
            => RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");

        private static string HashCodigo(string codigo)
            => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(codigo)));

        private static byte[] HashSenha(string senha)
            => SHA256.HashData(Encoding.UTF8.GetBytes(senha));

        // POST - gera o código e envia por e-mail
        public async Task SolicitarCodigoAsync(EsqueciSenhaDto dto, CancellationToken cancellationToken = default)
        {
            Funcionario? funcionario = await _funcionarioRepository.ObterPorEmailAsync(dto.Email.Trim(), cancellationToken);

            // Não revela se o e-mail está cadastrado (evita enumeração de contas)
            if (funcionario == null)
            {
                _logger.LogInformation("Solicitação de recuperação para e-mail não cadastrado: {Email}", dto.Email);
                return;
            }

            string codigo = GerarCodigo();

            await _codigoRepository.InutilizarPendentesAsync(funcionario.FuncionarioID, cancellationToken);
            await _codigoRepository.AdicionarAsync(new CodigoRecuperacaoSenha
            {
                FuncionarioID = funcionario.FuncionarioID,
                CodigoHash = HashCodigo(codigo),
                ExpiraEm = DateTime.UtcNow.AddMinutes(CodigoValidadeMinutos),
                CriadoEm = DateTime.UtcNow
            }, cancellationToken);

            await _emailService.EnviarCodigoRecuperacaoAsync(funcionario.Nome, funcionario.Email, codigo, cancellationToken);
        }

        // POST - valida o código e grava a nova senha
        public async Task RedefinirSenhaAsync(RedefinirSenhaDto dto, CancellationToken cancellationToken = default)
        {
            Funcionario? funcionario = await _funcionarioRepository.ObterPorEmailAsync(dto.Email.Trim(), cancellationToken);
            if (funcionario == null)
                throw new DomainException("Código inválido ou expirado.");

            CodigoRecuperacaoSenha? codigo = await _codigoRepository.ObterValidoAsync(
                funcionario.FuncionarioID,
                HashCodigo(dto.Codigo.Trim()),
                cancellationToken);

            if (codigo == null)
                throw new DomainException("Código inválido ou expirado.");

            await _codigoRepository.MarcarComoUsadoAsync(codigo.CodigoRecuperacaoSenhaID, cancellationToken);
            await _funcionarioRepository.AtualizarSenhaAsync(funcionario.FuncionarioID, HashSenha(dto.NovaSenha), cancellationToken);
        }
    }
}
