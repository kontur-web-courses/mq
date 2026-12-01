using MassTransit;
using MassTransit.Testing;
using Microsoft.Extensions.DependencyInjection;
using Models;
using consumer;

namespace Tests;

public class ConsumerTests
{
    [Fact]
    public async Task Consumer_consumes_message()
    {
        var messageId = Guid.NewGuid();

        await using var provider = new ServiceCollection()
            .AddMassTransitTestHarness(cfg => cfg.AddConsumer<MyConsumer>())
            .BuildServiceProvider(true);

        var harness = provider.GetTestHarness();
        await harness.Start();

        await harness.Bus.Publish(new MyMessage { MessageId = messageId, Content = "hello" });

        Assert.True(await harness.Consumed.Any<MyMessage>());

        var consumerHarness = harness.GetConsumerHarness<MyConsumer>();
        Assert.True(await consumerHarness.Consumed.Any<MyMessage>(x => x.Context.Message.MessageId == messageId));
    }
}
