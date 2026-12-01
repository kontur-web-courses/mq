using consumer;
using MassTransit;
using MassTransit.Testing;
using Microsoft.Extensions.DependencyInjection;
using Models;
using producer;

namespace mq.Tests;

public class MessagingTests
{
    [Fact]
    public async Task Publisher_SendsMessage_And_MyConsumer_ConsumesIt()
    {
        await using var provider = new ServiceCollection()
            .AddScoped<MyPublisher>()
            .AddMassTransitTestHarness(cfg =>
            {
                cfg.AddConsumer<MyConsumer>();
                cfg.UsingInMemory((context, busCfg) =>
                {
                    busCfg.ReceiveEndpoint("my-queue", e =>
                    {
                        e.ConfigureConsumer<MyConsumer>(context);
                    });
                });
            })
            .BuildServiceProvider(true);

        var harness = provider.GetRequiredService<ITestHarness>();
        await harness.Start();

        const string expectedContent = "I send weather forecast";
        using (var scope = provider.CreateScope())
        {
            var publisher = scope.ServiceProvider.GetRequiredService<MyPublisher>();
            await publisher.Publish(expectedContent);
        }

        Assert.True(await harness.Sent.Any<MyMessage>(x => x.Context.Message.Content == expectedContent));
        Assert.True(await harness.Consumed.Any<MyMessage>(x => x.Context.Message.Content == expectedContent));

        var consumerHarness = harness.GetConsumerHarness<MyConsumer>();
        Assert.True(await consumerHarness.Consumed.Any<MyMessage>(x =>
            x.Context.Message.Content == expectedContent &&
            x.Context.Message.MessageId != Guid.Empty));
    }

    [Fact]
    public async Task MyConsumer_ConsumesPublishedMessage_WithoutFaults()
    {
        await using var provider = new ServiceCollection()
            .AddMassTransitTestHarness(cfg =>
            {
                cfg.AddConsumer<MyConsumer>();
            })
            .BuildServiceProvider(true);

        var harness = provider.GetRequiredService<ITestHarness>();
        await harness.Start();

        var messageId = Guid.NewGuid();
        await harness.Bus.Publish(new MyMessage(messageId, "Direct harness message"));

        var consumerHarness = harness.GetConsumerHarness<MyConsumer>();
        Assert.True(await consumerHarness.Consumed.Any<MyMessage>(x =>
            x.Context.Message.MessageId == messageId &&
            x.Context.Message.Content == "Direct harness message"));
        Assert.False(await harness.Published.Any<Fault<MyMessage>>());
    }
}
