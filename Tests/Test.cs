using consumer;
using MassTransit;
using MassTransit.Testing;
using Microsoft.Extensions.DependencyInjection;
using Models;
using producer;

namespace Tests;

public class Test
{
    [Fact]
    public async Task Publisher_Should_Send_MyMessage_To_Queue()
    {
        await using var provider = new ServiceCollection()
            .AddMassTransitTestHarness(x =>
            {
                x.AddConsumer<MyConsumer>().Endpoint(e => e.Name = "my-queue");
            })
            .AddScoped<MyPublisher>()
            .BuildServiceProvider(true);

        var harness = await provider.StartTestHarness();

        using var scope = provider.CreateScope();
        var publisher = scope.ServiceProvider.GetRequiredService<MyPublisher>();

        await publisher.Publish("weather");

        Assert.True(await harness.Sent.Any<MyMessage>(x => x.Context.Message.Content == "weather"));
        Assert.True(await harness.Consumed.Any<MyMessage>());
    }
}