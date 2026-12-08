using consumer;
using MassTransit;
using MassTransit.Testing;
using Microsoft.Extensions.DependencyInjection;
using Models;
using producer;

namespace Tests;

public class TestHarnessTests
{
    [Fact]
    public async Task Comsumer_consumes_published_message()
    {
        await using var provider = new ServiceCollection()
            .AddMassTransitTestHarness(x => x.AddConsumer<MyConsumer>())
            .BuildServiceProvider(true);

        var harness = provider.GetTestHarness();
        await harness.Start();

        var messageId = Guid.NewGuid();
        const string content = "test";

        await harness.Bus.Publish(new MyMessage { MessageId = messageId, Content = content });

        Assert.True(await harness.GetConsumerHarness<MyConsumer>().Consumed.Any<MyMessage>());
        Assert.True(await harness.Consumed.Any<MyMessage>(x => x.Context.Message.MessageId == messageId));
    }

    [Fact]
    public async Task Publisher_sends_to_my_queue_and_consumer_consumes()
    {
        await using var provider = new ServiceCollection()
            .AddMassTransitTestHarness(x =>
            {
                x.AddConsumer<MyConsumer>();

                x.UsingInMemory(
                    (context, bus) =>
                    {
                        bus.ReceiveEndpoint(
                            "my-queue",
                            e => e.ConfigureConsumer<MyConsumer>(context)
                        );
                    }
                );
            })
            .AddScoped<MyPublisher>()
            .BuildServiceProvider(true);

        var harness = provider.GetTestHarness();
        await harness.Start();

        const string content = "test";

        using (var scope = provider.CreateScope())
        {
            var publisher = scope.ServiceProvider.GetRequiredService<MyPublisher>();

            await publisher.Publish(content);
        }

        Assert.True(await harness.Sent.Any<MyMessage>(x => x.Context.Message.Content == content));
        Assert.True(
            await harness.Consumed.Any<MyMessage>(x => x.Context.Message.Content == content)
        );
    }
}
