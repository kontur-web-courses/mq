using MassTransit;
using MassTransit.Testing;
using Microsoft.Extensions.DependencyInjection;
using Models;
using consumer;
using producer;

namespace Tests;

public class EndToEndTests
{
    [Fact]
    public async Task Message_sent_by_publisher_is_consumed_by_consumer()
    {
        await using var provider = new ServiceCollection()
            .AddScoped<MyPublisher>()
            .AddMassTransitTestHarness(cfg =>
            {
                cfg.AddConsumer<MyConsumer>().Endpoint(e => e.Name = "my-queue");
            })
            .BuildServiceProvider(true);

        var harness = provider.GetTestHarness();
        await harness.Start();

        using var scope = provider.CreateScope();
        var publisher = scope.ServiceProvider.GetRequiredService<MyPublisher>();
        await publisher.Publish("round-trip");

        Assert.True(await harness.Sent.Any<MyMessage>());
        Assert.True(await harness.Consumed.Any<MyMessage>(x => x.Context.Message.Content == "round-trip"));
    }
}
