using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace SecurityFootage.Infrastructure.Services
{
    public class EventWorker : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IHostApplicationLifetime _applicationLifetime;

        public EventWorker(IServiceScopeFactory scopeFactory, IHostApplicationLifetime applicationLifetime)
        {
            _scopeFactory = scopeFactory;
            _applicationLifetime = applicationLifetime;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using (var startup = CancellationTokenSource.CreateLinkedTokenSource(
                       _applicationLifetime.ApplicationStarted, stoppingToken))
            {
                await Task.Delay(Timeout.InfiniteTimeSpan, startup.Token)
                          .ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
            }

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await using var scope = _scopeFactory.CreateAsyncScope();

                    var eventProcessing = scope.ServiceProvider.GetRequiredService<EventProcessing>();

                    bool processed = await eventProcessing.ProcessEvent(stoppingToken);

                    if (!processed)
                    {
                        await Task.Delay(30000, stoppingToken);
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
