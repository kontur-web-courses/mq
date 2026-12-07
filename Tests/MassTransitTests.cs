using consumer;
using MassTransit;
using MassTransit.Testing;
using Microsoft.Extensions.DependencyInjection;
using Models;
using producer;

namespace Tests;

public class MassTransitTests
{
    private const string TestContent = "test-content";

    [Fact]
    public async Task Producer_Should_Send_Message()
    {
        await using var provider = new ServiceCollection()
            .AddMassTransitTestHarness()
            .BuildServiceProvider();

        var harness = await provider.StartTestHarness();
        var publisher = new MyPublisher(harness.Bus);

        await publisher.Publish(TestContent);

        Assert.True(await harness.Sent.Any<MyMessage>(x => x.Context.Message.Content == TestContent));
    }

    [Fact]
    public async Task Consumer_Should_Consume_Message()
    {
        await using var provider = new ServiceCollection()
            .AddMassTransitTestHarness(x => x.AddConsumer<MyConsumer>())
            .BuildServiceProvider();

        var harness = await provider.StartTestHarness();

        await harness.Bus.Publish(new MyMessage { Content = TestContent });

        var consumer = harness.GetConsumerHarness<MyConsumer>();
        Assert.True(await consumer.Consumed.Any<MyMessage>(x => x.Context.Message.Content == TestContent));
    }
}