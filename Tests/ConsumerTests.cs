using MassTransit;
using MassTransit.Testing;
using Models;
using Xunit;

namespace Tests;

public class ConsumerTests
{
    [Fact]
    public async Task Message_sent_to_input_queue_is_consumed_by_my_consumer()
    {
        var harness = new InMemoryTestHarness();
        harness.Consumer<MyConsumer>();

        await harness.Start();
        try
        {
            await harness.InputQueueSendEndpoint.Send(new BaseModel
            {
                Id = Guid.NewGuid(),
                Name = "Test message",
                Description = "Test description"
            });

            var consumed = harness.Consumed.Select<BaseModel>().ToList();

            Assert.Single(consumed);
            Assert.Equal("Test message", consumed[0].Context.Message.Name);
            Assert.Equal("Test description", consumed[0].Context.Message.Description);
        }
        finally
        {
            await harness.Stop();
            harness.Dispose();
        }
    }

    [Fact]
    public async Task Published_message_is_consumed_by_my_consumer()
    {
        var harness = new InMemoryTestHarness();
        harness.Consumer<MyConsumer>();

        await harness.Start();
        try
        {
            await harness.Bus.Publish(new BaseModel
            {
                Id = Guid.NewGuid(),
                Name = "Published message",
                Description = "Published via the test bus"
            });

            Assert.True(await harness.Consumed.Any<BaseModel>(),
                "The published BaseModel message was not consumed by MyConsumer");
        }
        finally
        {
            await harness.Stop();
            harness.Dispose();
        }
    }
}