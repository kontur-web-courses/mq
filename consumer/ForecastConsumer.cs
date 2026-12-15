using MassTransit;
using Models;

namespace Consumer;

public sealed class ForecastConsumer(ILogger<ForecastConsumer> logger) : IConsumer<ForecastGenerated>
{
    public Task Consume(ConsumeContext<ForecastGenerated> context)
    {
        var message = context.Message;
        foreach (var day in message.Forecast)
        {
            logger.LogInformation("[{MessageId}] {Date:yyyy-MM-dd} {TemperatureC} °C, {Summary}",
                message.MessageId, day.Date, day.TemperatureC, day.Summary);
        }

        return Task.CompletedTask;
    }
}
