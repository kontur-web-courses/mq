using MassTransit;
using MassTransit.Testing;
using Microsoft.Extensions.DependencyInjection;
using Models;
using producer;

namespace Tests;

public class PublisherTests
{
    [Fact]
    public async Task Publisher_sends_message_to_the_queue()
    {
        await using var provider = new ServiceCollection()
            .AddScoped<MyPublisher>()
            .AddMassTransitTestHarness()
            .BuildServiceProvider(true);

        var harness = provider.GetTestHarness();
        await harness.Start();

        using var scope = provider.CreateScope();
        var publisher = scope.ServiceProvider.GetRequiredService<MyPublisher>();
        await publisher.Publish("Weather forecast requested");

        Assert.True(await harness.Sent.Any<MyMessage>());
        Assert.True(await harness.Sent.Any<MyMessage>(x => x.Context.Message.Content == "Weather forecast requested"));
    }
}
