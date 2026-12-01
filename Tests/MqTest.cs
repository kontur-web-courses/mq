using consumer;
using MassTransit;
using MassTransit.Testing;
using Microsoft.Extensions.DependencyInjection;
using Models;
using NUnit.Framework;
using producer;

namespace Tests;

public class MqTest
{
    private ServiceProvider _provider = null!;
    private ITestHarness _harness = null!;

    [SetUp]
    public async Task SetUp()
    {
        _provider = new ServiceCollection()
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

        _harness = _provider.GetRequiredService<ITestHarness>();
        await _harness.Start();
    }

    [TearDown]
    public async Task TearDown()
    {
        await _harness.Stop();
        await _provider.DisposeAsync();
    }
    
    [Test]
    public async Task Should_Consume_Message_With_Expected_Content()
    {
        var messageId = Guid.NewGuid();
        await _harness.Bus.Publish(new DefaultMessage { MessageId = messageId, Content = "hello world" });

        var isConsumed = await _harness.Consumed.Any<DefaultMessage>(x =>
            x.Context.Message.MessageId == messageId &&
            x.Context.Message.Content == "hello world");

        Assert.That(isConsumed, Is.True);
        Assert.That(await _harness.Consumed.Any<DefaultMessage>(), Is.True);
        Assert.That(await _harness.Published.Any<Fault<DefaultMessage>>(), Is.False);
    }
    
    [Test]
    public async Task Should_Publish_Fault_When_Content_Is_Empty()
    {
        await _harness.Bus.Publish(new DefaultMessage { MessageId = Guid.NewGuid(), Content = "" });

        Assert.That(await _harness.Consumed.Any<DefaultMessage>(), Is.True);
        Assert.That(await _harness.Published.Any<Fault<DefaultMessage>>(), Is.True);
    }
    
    [Test]
    public async Task Publish_Should_Send_DefaultMessage()
    {
        var publisher = new MyPublisher(_harness.Bus);
        var expectedContent = "hello world";

        await publisher.Publish(expectedContent);
        
        var isSent = await _harness.Sent.Any<DefaultMessage>(x =>
            x.Context.Message.Content == expectedContent &&
            x.Context.Message.MessageId != Guid.Empty);

        Assert.That(isSent, Is.True);
    }
    
    [Test]
    public async Task Publish_Should_Send_And_Consume_Message()
    {
        var publisher = new MyPublisher(_harness.Bus);

        var expectedContent = "hello world";
        await publisher.Publish(expectedContent);

        Assert.That(await _harness.Sent.Any<DefaultMessage>(x => x.Context.Message.Content == expectedContent), Is.True);
        Assert.That(await _harness.Consumed.Any<DefaultMessage>(x => x.Context.Message.Content == expectedContent), Is.True);
    }

}