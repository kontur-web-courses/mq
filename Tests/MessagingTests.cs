using Consumer;
using MassTransit;
using MassTransit.Testing;
using Microsoft.Extensions.DependencyInjection;
using Models;
using Producer;

namespace Tests;

public class MessagingTests
{
    [Fact]
    public async Task Publisher_SendsMessageToQueue()
    {
        await using var provider = new ServiceCollection()
            .AddMassTransitTestHarness()
            .AddScoped<MyPublisher>()
            .BuildServiceProvider(true);

        var harness = provider.GetRequiredService<ITestHarness>();
        await harness.Start();

        using var scope = provider.CreateScope();
        await scope.ServiceProvider.GetRequiredService<MyPublisher>().Publish("hello");

        Assert.True(await harness.Sent.Any<MyMessage>(x =>
            x.Context.Message.Content == "hello"
            && x.Context.Message.MessageId != Guid.Empty
            && x.Context.DestinationAddress!.AbsolutePath.EndsWith("/" + MyPublisher.QueueName)));
    }

    [Fact]
    public async Task Consumer_ConsumesMessage()
    {
        await using var provider = new ServiceCollection()
            .AddMassTransitTestHarness(x => x.AddConsumer<MyConsumer>())
            .BuildServiceProvider(true);

        var harness = provider.GetRequiredService<ITestHarness>();
        await harness.Start();

        var message = new MyMessage { MessageId = Guid.NewGuid(), Content = "consume me" };
        await harness.Bus.Publish(message);

        var consumerHarness = harness.GetConsumerHarness<MyConsumer>();
        Assert.True(await consumerHarness.Consumed.Any<MyMessage>(x => x.Context.Message.MessageId == message.MessageId));
        Assert.False(await harness.Published.Any<Fault<MyMessage>>());
    }

    [Fact]
    public async Task MessageFromPublisher_IsConsumedFromMyQueue()
    {
        await using var provider = new ServiceCollection()
            .AddMassTransitTestHarness(x =>
                x.AddConsumer<MyConsumer>().Endpoint(e => e.Name = MyPublisher.QueueName))
            .AddScoped<MyPublisher>()
            .BuildServiceProvider(true);

        var harness = provider.GetRequiredService<ITestHarness>();
        await harness.Start();

        using var scope = provider.CreateScope();
        await scope.ServiceProvider.GetRequiredService<MyPublisher>().Publish("end-to-end");

        var consumerHarness = harness.GetConsumerHarness<MyConsumer>();
        Assert.True(await consumerHarness.Consumed.Any<MyMessage>(x => x.Context.Message.Content == "end-to-end"));
    }
}
