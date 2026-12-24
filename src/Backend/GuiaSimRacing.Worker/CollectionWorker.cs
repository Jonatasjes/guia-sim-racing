namespace GuiaSimRacing.Worker;

/// <summary>
/// Confere de hora em hora quais anúncios já podem ser coletados de novo. Assim o intervalo vale mesmo
/// que o worker seja desligado e ligado no meio do dia.
/// </summary>
public class CollectionWorker : BackgroundService
{
    private static readonly TimeSpan CHECK_INTERVAL = TimeSpan.FromHours(1);

    // Quando a API ainda está subindo ou caiu, tenta de novo logo.
    private static readonly TimeSpan RETRY_INTERVAL = TimeSpan.FromMinutes(1);

    private readonly PriceCollection _collection;
    private readonly ILogger<CollectionWorker> _logger;

    public CollectionWorker(PriceCollection collection, ILogger<CollectionWorker> logger)
    {
        _collection = collection;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (stoppingToken.IsCancellationRequested == false)
        {
            var wait = CHECK_INTERVAL;

            try
            {
                await _collection.Run(onlyDue: true, stoppingToken);
            }
            catch (Exception exception) when (stoppingToken.IsCancellationRequested == false)
            {
                _logger.LogError("A rodada falhou e será repetida em {Minutes} minuto(s): {Message}", RETRY_INTERVAL.TotalMinutes, exception.Message);
                wait = RETRY_INTERVAL;
            }

            await Task.Delay(wait, stoppingToken);
        }
    }
}
