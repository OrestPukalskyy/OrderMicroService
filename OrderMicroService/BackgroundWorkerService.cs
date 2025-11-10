using MassTransit;
using OrderMicroService.Data;

using OrderMicroService.Contracts;
using Microsoft.EntityFrameworkCore;

public class BackgroundWorkerService : BackgroundService, IConsumer<OrderCreatedMessage>
{
    readonly ILogger<BackgroundWorkerService> _logger;
    private readonly IServiceScopeFactory scopeFactory;  

    public BackgroundWorkerService(ILogger<BackgroundWorkerService> logger, IServiceScopeFactory scopeFactory)
    {
        _logger = logger;        
        this.scopeFactory = scopeFactory;
    }

    public async Task Consume(ConsumeContext<OrderCreatedMessage> context)
    {
        _logger.LogInformation("Some validation started");
        await Task.Delay(2000);
        _logger.LogInformation("Some validation finished");
        _logger.LogInformation("Some calculation started");
        await Task.Delay(2000);
        _logger.LogInformation("Some calculation finished");

        using (var scope = scopeFactory.CreateScope())
        {
            var orderDBContext = scope.ServiceProvider.GetRequiredService<OrderDBContext>();
            var order = await orderDBContext.OrderModel.FirstOrDefaultAsync(x => x.Id == context.Message.Id);
            if (order != null)
            {
                order.IsProcessed = true;
                await orderDBContext.SaveChangesAsync();
            }
        }
    }

    protected async override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested) 
        {
            _logger.LogInformation("Worker running:{time}", DateTimeOffset.Now);
            await Task.Delay(10000, stoppingToken);
        }
    }
}
