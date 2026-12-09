using Consumer;
using MassTransit;
using MassTransit.Testing;
using Microsoft.Extensions.DependencyInjection;
using Models;
using Xunit;

namespace Tests;

public class MyConsumerTests : IAsyncLifetime
{
    private ServiceProvider _provider = null!;
    private ITestHarness _harness = null!;
    private IConsumerTestHarness<MyConsumer> _consumerHarness = null!;

    public async Task InitializeAsync()
    {
        _provider = new ServiceCollection()
            .AddMassTransitTestHarness(x =>
            {
                x.AddConsumer<MyConsumer>();
            })
            .BuildServiceProvider(true);

        _harness = await _provider.StartTestHarness();
        _consumerHarness = _harness.GetConsumerHarness<MyConsumer>();
    }

    public async Task DisposeAsync()
    {
        await _provider.DisposeAsync();
    }

    [Fact]
    public async Task Should_Consume_MyMessage()
    {
        await _harness.Bus.Publish(new MyMessage
        {
            MessageId = Guid.NewGuid(),
            Content = "hello from test"
        });

        Assert.True(await _consumerHarness.Consumed.Any<MyMessage>());
    }
}