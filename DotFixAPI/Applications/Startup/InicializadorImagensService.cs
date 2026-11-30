using DotFixAPI.Applications.Conversao;
using DotFixAPI.Interfaces;

namespace DotFixAPI.Applications.Startup
{
    public sealed class InicializadorImagensService(
        IServiceScopeFactory scopeFactory,
        ILogger<InicializadorImagensService> logger) : IHostedService
    {
        public async Task StartAsync(CancellationToken cancellationToken)
        {
            using IServiceScope scope = scopeFactory.CreateScope();

            var avatarService = scope.ServiceProvider.GetRequiredService<IAvatarService>();
            var equipeRepo = scope.ServiceProvider.GetRequiredService<IEquipeRepository>();
            var funcionarioRepo = scope.ServiceProvider.GetRequiredService<IFuncionarioRepository>();

            var equipes = await equipeRepo.ListarAsync(cancellationToken);
            foreach (var equipe in equipes)
            {
                if (equipe.Imagem is null or { Length: 0 })
                {
                    equipe.Imagem = avatarService.GerarPng(equipe.NomeEquipe);
                    await equipeRepo.AtualizarAsync(equipe, null, cancellationToken);
                }
            }

            var funcionarios = await funcionarioRepo.ListarAsync(cancellationToken);
            foreach (var funcionario in funcionarios)
            {
                if (funcionario.Imagem is null or { Length: 0 })
                {
                    funcionario.Imagem = avatarService.GerarPng(funcionario.Nome);
                    await funcionarioRepo.AtualizarAsync(funcionario, cancellationToken);
                }
            }

            logger.LogInformation("Verificação inicial de imagens de equipes e funcionários concluída.");
        }

        public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }
}