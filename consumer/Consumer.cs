using MassTransit;
using Models;

namespace consumer;

public class Consumer : IConsumer<AbobaMessage>
{
    public Task Consume(ConsumeContext<AbobaMessage> context)
    {
        Console.WriteLine($"{context.Message.Message}: {context.Message.AbobaCount}");
        return Task.CompletedTask;
    }
}
