using AuctionSystem.Core.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace AuctionSystem.Service.Workers;

public class AuctionWorker : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;

    public AuctionWorker(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using (var scope = _serviceProvider.CreateScope())
            {
                var auctionService = scope.ServiceProvider.GetRequiredService<IAuctionService>();
                await auctionService.CloseExpiredAuctionsAsync();
            }

            // בדיקה כל דקה
            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
        }
    }
}