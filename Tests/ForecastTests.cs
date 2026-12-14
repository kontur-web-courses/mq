using Consumer;
using MassTransit;
using MassTransit.Testing;
using Microsoft.Extensions.DependencyInjection;
using Models;
using Producer;

namespace Tests;

public class ForecastTests
{
    private static ServiceProvider CreateProvider() => new ServiceCollection()
        .AddScoped<ForecastPublisher>()
        .AddMassTransitTestHarness(config =>
        {
            config.AddConsumer<ForecastConsumer>();
            config.UsingInMemory((context, bus) =>
            {
                bus.ReceiveEndpoint(ForecastGenerated.QueueName, endpoint =>
                {
                    endpoint.UseInMemoryOutbox(context);
                    endpoint.ConfigureConsumer<ForecastConsumer>(context);
                });
            });
        })
        .BuildServiceProvider(true);

    [Fact]
    public async Task PublisherSendsForecastToNamedQueue()
    {
        await using var provider = CreateProvider();
        var harness = await provider.StartTestHarness();
        await using var scope = provider.CreateAsyncScope();
        var publisher = scope.ServiceProvider.GetRequiredService<ForecastPublisher>();
        WeatherForecast[] forecast = [new(new DateOnly(2026, 1, 1), -5, "Cold")];

        await publisher.SendAsync(forecast, CancellationToken.None);

        Assert.True(await harness.Sent.Any<ForecastGenerated>(sent =>
            sent.Context.DestinationAddress!.AbsolutePath == "/" + ForecastGenerated.QueueName &&
            sent.Context.Message.MessageId != Guid.Empty &&
            sent.Context.Message.Forecast.SequenceEqual(forecast)));
    }

    [Fact]
    public async Task ConsumerReceivesAllDaysWithOriginalMessageId()
    {
        await using var provider = CreateProvider();
        var harness = await provider.StartTestHarness();
        await using var scope = provider.CreateAsyncScope();
        var publisher = scope.ServiceProvider.GetRequiredService<ForecastPublisher>();
        var forecast = Enumerable.Range(1, 5)
            .Select(day => new WeatherForecast(new DateOnly(2026, 1, day), day, "Cool"))
            .ToArray();

        await publisher.SendAsync(forecast, CancellationToken.None);

        var sent = harness.Sent.Select<ForecastGenerated>().First().Context.Message;
        var consumer = harness.GetConsumerHarness<ForecastConsumer>();
        Assert.True(await consumer.Consumed.Any<ForecastGenerated>(received =>
            received.Exception == null &&
            received.Context.Message.MessageId == sent.MessageId &&
            received.Context.Message.Forecast.SequenceEqual(forecast)));
    }
}
