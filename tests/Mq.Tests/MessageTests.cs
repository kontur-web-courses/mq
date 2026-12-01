using MassTransit;
using MassTransit.Testing;
using Microsoft.Extensions.DependencyInjection;
using Models;
using producer;
using consumer;

namespace Mq.Tests;

public class MessageTests
{
    [Test]
    public async Task Publisher_SendsMessage()
    {
        await using var provider = new ServiceCollection()
            .AddMassTransitTestHarness(_ => { })
            .AddScoped<MyPublisher>()
            .BuildServiceProvider(true);

        var harness = await provider.StartTestHarness();
        using var scope = provider.CreateScope();
        var publisher = scope.ServiceProvider.GetRequiredService<MyPublisher>();

        await publisher.Publish("hello");

        Assert.That(await harness.Sent.Any<Message>(x => x.Context.Message.Text == "hello"));
    }

    [Test]
    public async Task Consumer_ConsumesMessage()
    {
        await using var provider = new ServiceCollection()
            .AddMassTransitTestHarness(x => x.AddConsumer<MyConsumer>())
            .BuildServiceProvider(true);

        var harness = await provider.StartTestHarness();

        await harness.Bus.Publish(new Message { Text = "hello" });

        Assert.That(await harness.Consumed.Any<Message>(x => x.Context.Message.Text == "hello"));
    }

    [Test]
    public async Task EndToEnd_PublisherToConsumer()
    {
        await using var provider = new ServiceCollection()
            .AddMassTransitTestHarness(x =>
            {
                x.AddConsumer<MyConsumer>();
                x.UsingInMemory((context, cfg) =>
                {
                    cfg.ReceiveEndpoint("my-queue", e => e.Consumer<MyConsumer>(context));
                    cfg.ConfigureEndpoints(context);
                });
            })
            .AddScoped<MyPublisher>()
            .BuildServiceProvider(true);

        var harness = await provider.StartTestHarness();
        using var scope = provider.CreateScope();
        var publisher = scope.ServiceProvider.GetRequiredService<MyPublisher>();

        await publisher.Publish("end_to_end");

        Assert.That(await harness.Sent.Any<Message>(x => x.Context.Message.Text == "end_to_end"));
        Assert.That(await harness.Consumed.Any<Message>(x => x.Context.Message.Text == "end_to_end"));
    }
}