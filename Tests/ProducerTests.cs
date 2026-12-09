using MassTransit;
using MassTransit.Testing;
using Models;
using Xunit;

namespace Tests;

public class ProducerTests
{
    [Fact]
    public async Task MyPublisher_sends_message_to_my_queue()
    {
        var harness = new InMemoryTestHarness();
        harness.OnConfigureInMemoryBus += configurator =>
        {
            configurator.ReceiveEndpoint("my-queue", endpoint =>
            {
                endpoint.Consumer(() => new MyConsumer());
            });
        };

        await harness.Start();
        try
        {
            var publisher = new MyPublisher(harness.Bus);

            await publisher.Publish(new BaseModel
            {
                Id = Guid.NewGuid(),
                Name = "Producer message",
                Description = "Sent by MyPublisher to queue:my-queue"
            });

            var consumed = harness.Consumed.Select<BaseModel>().ToList();

            Assert.Single(consumed);
            Assert.Equal("Producer message", consumed[0].Context.Message.Name);
            Assert.Equal("Sent by MyPublisher to queue:my-queue", consumed[0].Context.Message.Description);
        }
        finally
        {
            await harness.Stop();
            harness.Dispose();
        }
    }
}