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
                await using var scope = _scopeFactory.CreateAsyncScope();

                var eventProcessing = scope.ServiceProvider.GetRequiredService<EventProcessing>();

                var _event = eventProcessing.GetEventAsync(stoppingToken);

                if (_event == null)
                {
                    continue;
                }

                await eventProcessing.ProcessEvent(stoppingToken);
            }
        }
    }
}