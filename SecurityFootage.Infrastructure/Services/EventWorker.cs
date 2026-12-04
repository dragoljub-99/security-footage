using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace SecurityFootage.Infrastructure.Services
{
    public class EventWorker : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public EventWorker(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await using var scope = _scopeFactory.CreateAsyncScope();

                    var eventProcessing = scope.ServiceProvider.GetRequiredService<EventProcessing>();

                    bool processed = await eventProcessing.ProcessEvent(stoppingToken);

                    if (!processed)
                    {
                        await Task.Delay(1000, stoppingToken);
                    }
                }
                catch(OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }

            }
        }
    }
}