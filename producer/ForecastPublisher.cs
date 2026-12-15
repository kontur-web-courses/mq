using MassTransit;
using Models;

namespace Producer;

public sealed class ForecastPublisher(ISendEndpointProvider endpoints)
{
    private static readonly Uri QueueAddress = new($"queue:{ForecastGenerated.QueueName}");

    public async Task SendAsync(WeatherForecast[] forecast, CancellationToken cancellationToken)
    {
        var endpoint = await endpoints.GetSendEndpoint(QueueAddress);
        await endpoint.Send(new ForecastGenerated(Guid.NewGuid(), forecast), cancellationToken);
    }
}
