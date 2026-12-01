using System;
using System.Linq;
using System.Threading.Tasks;
using consumer;
using MassTransit;
using MassTransit.Testing;
using Microsoft.Extensions.DependencyInjection;
using Models;
using NUnit.Framework;

public class MessageDeliveryTests
{
    [Test]
    public async Task Publish_SendsMessageToMyQueue_AndMyConsumerProcessesIt()
    {
        const string content = "Weather forecast requested";

        await using var provider = new ServiceCollection()
            .AddScoped<MyPublisher>()
            .AddMassTransitTestHarness(config =>
            {
                config.AddConsumer<MyConsumer>();
                config.SetTestTimeouts(testInactivityTimeout: TimeSpan.FromSeconds(5));

                config.UsingInMemory((context, cfg) =>
                {
                    cfg.ReceiveEndpoint("my-queue", endpoint =>
                    {
                        endpoint.UseInMemoryOutbox(context);
                        endpoint.ConfigureConsumer<MyConsumer>(context);
                    });
                });
            })
            .BuildServiceProvider(validateScopes: true);

        var harness = provider.GetRequiredService<ITestHarness>();
        await harness.Start();

        await using var scope = provider.CreateAsyncScope();
        var publisher = scope.ServiceProvider.GetRequiredService<MyPublisher>();
        await publisher.Publish(content);

        Assert.That(await harness.Sent.Any<MyMessage>(), Is.True);

        var sent = harness.Sent.Select<MyMessage>().First().Context.Message;
        Assert.That(sent.Content, Is.EqualTo(content));
        Assert.That(sent.MessageId, Is.Not.EqualTo(Guid.Empty));

        var consumerHarness = harness.GetConsumerHarness<MyConsumer>();
        var processed = await consumerHarness.Consumed.Any<MyMessage>(entry =>
            entry.Context.Message.MessageId == sent.MessageId &&
            entry.Context.Message.Content == content &&
            entry.Exception == null);

        Assert.That(processed, Is.True,
            "MyConsumer должен обработать отправленное сообщение.");
    }
}