using MassTransit;
using MassTransit.Testing;
using Microsoft.Extensions.DependencyInjection;
using Models;

namespace mq.Tests;

public sealed class MessageFlowTests
{
    [Fact]
    public async Task Publisher_sends_message_to_consumer()
    {
        var services = new ServiceCollection();
        services.AddMassTransitTestHarness(config =>
        {
            config.AddConsumer<MyConsumer>();
            config.UsingInMemory((context, cfg) =>
            {
                cfg.ReceiveEndpoint("my-queue", endpoint =>
                {
                    endpoint.UseInMemoryOutbox(context);
                    endpoint.ConfigureConsumer<MyConsumer>(context);
                });
            });
        });
        services.AddScoped<MyPublisher>();

        await using var provider = services.BuildServiceProvider();
        var harness = provider.GetRequiredService<ITestHarness>();
        await harness.Start();

        await using var scope = provider.CreateAsyncScope();
        var publisher = scope.ServiceProvider.GetRequiredService<MyPublisher>();

        await publisher.Publish("TestHarness message", CancellationToken.None);

        Assert.True(await harness.Sent.Any<MyMessage>());
        Assert.True(await harness.GetConsumerHarness<MyConsumer>().Consumed.Any<MyMessage>());
    }
}
