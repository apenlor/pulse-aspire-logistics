namespace Pulse.Processor;

// Worker inherits from BackgroundService (similar to extends Thread or implements CommandLineRunner).
// We use a Primary Constructor to inject ILogger<Worker> directly into the class definition.
public class Worker(ILogger<Worker> logger) : BackgroundService
{
    // ExecuteAsync is the main loop of the background task.
    // It runs continuously until the application is shut down (stoppingToken is triggered).
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            if (logger.IsEnabled(LogLevel.Information))
            {
                logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);
            }
            
            // Non-blocking wait (releases the thread back to the pool, asynchronous sleep).
            await Task.Delay(1000, stoppingToken);
        }
    }
}
