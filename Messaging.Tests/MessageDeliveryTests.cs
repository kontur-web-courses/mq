using Consumer;
using MassTransit;
using MassTransit.Testing;
using Microsoft.Extensions.DependencyInjection;
using Models;
using Producer;

namespace Messaging.Tests;

public class MessageDeliveryTests
{
    [Fact]
    public async Task PublisherSendsMessageToQueueAndConsumerReceivesIt()
    {
        await using var provider = new ServiceCollection()
            .AddScoped<MyPublisher>()
            .AddMassTransitTestHarness(config =>
            {
                config.SetTestTimeouts(testInactivityTimeout: TimeSpan.FromSeconds(5));
                config.AddConsumer<MyConsumer>();
                config.UsingInMemory((context, bus) =>
                {
                    bus.ReceiveEndpoint("my-queue", endpoint =>
                    {
                        endpoint.UseInMemoryOutbox(context);
                        endpoint.ConfigureConsumer<MyConsumer>(context);
                    });
                });
            })
            .BuildServiceProvider(validateScopes: true);

        var harness = provider.GetTestHarness();
        await harness.Start();
        await using var scope = provider.CreateAsyncScope();
        var publisher = scope.ServiceProvider.GetRequiredService<MyPublisher>();

        const string content = "Weather forecast requested";
        await publisher.Publish(content);

        Assert.True(await harness.Sent.Any<MyMessage>(sent =>
            sent.Context.DestinationAddress?.AbsolutePath == "/my-queue" &&
            sent.Context.Message.MessageId != Guid.Empty &&
            sent.Context.Message.Content == content));
        var message = harness.Sent.Select<MyMessage>().First().Context.Message;

        var consumer = harness.GetConsumerHarness<MyConsumer>();
        Assert.True(await consumer.Consumed.Any<MyMessage>(consumed =>
            consumed.Context.Message.MessageId == message.MessageId &&
            consumed.Context.Message.Content == content));
    }
}
