using Consumer;
using MassTransit;
using MassTransit.Testing;
using Microsoft.Extensions.DependencyInjection;
using Models;
using Producer;
using Xunit;

namespace Tests;

public class MessageDeliveryTests
{
    [Fact]
    public async Task PublisherSendsMessageToConsumer()
    {
        await using var services = new ServiceCollection()
            .AddScoped<MyPublisher>()
            .AddMassTransitTestHarness(config =>
            {
                config.SetTestTimeouts(testInactivityTimeout: TimeSpan.FromSeconds(5));
                config.AddConsumer<MyConsumer>();
                config.UsingInMemory((context, bus) =>
                {
                    bus.ReceiveEndpoint("my-queue", endpoint =>
                        endpoint.ConfigureConsumer<MyConsumer>(context));
                });
            })
            .BuildServiceProvider(true);

        var harness = services.GetTestHarness();
        await harness.Start();

        const string content = "Weather forecast generated.";
        var publisher = harness.Scope.ServiceProvider.GetRequiredService<MyPublisher>();
        await publisher.Publish(content);

        var sent = harness.Sent.Select<MyMessage>().First().Context.Message;
        Assert.NotEqual(Guid.Empty, sent.MessageId);
        Assert.Equal(content, sent.Content);
        Assert.True(await harness.GetConsumerHarness<MyConsumer>().Consumed.Any<MyMessage>(
            message => message.Context.Message.MessageId == sent.MessageId &&
                       message.Context.Message.Content == content));
    }
}
