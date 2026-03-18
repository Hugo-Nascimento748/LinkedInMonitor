using LinkedInMonitor.Application.Services;

namespace LinkedInMonitor.Worker;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly IServiceScopeFactory _scopeFactory;

    // Palavras-chave que você quer buscar
    private readonly string[] _keywords = { "estágio C#", "estágio .NET", "estágio desenvolvedor" };

    public Worker(ILogger<Worker> logger, IServiceScopeFactory scopeFactory)
    {
        _logger = logger;
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            _logger.LogInformation("Monitorando LinkedIn em: {time}", DateTimeOffset.Now);

            using (var scope = _scopeFactory.CreateScope())
            {
                var monitorService = scope.ServiceProvider.GetRequiredService<MonitorService>();

                foreach (var term in _keywords)
                {
                    _logger.LogInformation("Buscando por: {term}", term);
                    await monitorService.ExecuteSearchAsync(term);
                }
            }

            // Espera 1 hora entre as buscas (para não estourar o limite de 100 buscas/dia do Google)
            _logger.LogInformation("Aguardando próxima rodada...");
            await Task.Delay(TimeSpan.FromHours(4), stoppingToken);
        }
    }
}