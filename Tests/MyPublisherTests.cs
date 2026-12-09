using MassTransit;
using MassTransit.Testing;
using Microsoft.Extensions.DependencyInjection;
using Models;
using Producer;
using Xunit;

namespace Tests;

public class MyPublisherTests : IAsyncLifetime
{
    private ServiceProvider _provider = null!;
    private ITestHarness _harness = null!;

    public async Task InitializeAsync()
    {
        _provider = new ServiceCollection()
            .AddMassTransitTestHarness(x => { })
            .BuildServiceProvider(true);

        _harness = await _provider.StartTestHarness();
    }

    public async Task DisposeAsync()
    {
        await _provider.DisposeAsync();
    }

    [Fact]
    public async Task Should_Send_To_MyQueue()
    {
        var publisher = new MyPublisher(_harness.Bus);

        await publisher.Publish("test content", CancellationToken.None);

        Assert.True(await _harness.Sent.Any<MyMessage>());
    }
}