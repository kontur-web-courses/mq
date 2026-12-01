using MassTransit.Testing;
using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using Models;
using Xunit;

public class Class1ConsumerTests
{
    [Fact]
    public async Task Sends_and_consumes_class1_message()
    {
        await using var provider = new ServiceCollection()
            .AddMassTransitTestHarness(config => config.AddConsumer<TestClass1Consumer>())
            .BuildServiceProvider(true);
        var harness = provider.GetRequiredService<ITestHarness>();
        await harness.Start();

        await harness.Bus.Publish(new Class1 { Name = "test" });

        Assert.True(await harness.Consumed.Any<Class1>());
    }

    private sealed class TestClass1Consumer : IConsumer<Class1>
    {
        public Task Consume(ConsumeContext<Class1> context) => Task.CompletedTask;
    }
}
