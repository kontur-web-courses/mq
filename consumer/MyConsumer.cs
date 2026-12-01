using MassTransit;
using Models;

namespace consumer;

public class MyConsumer: IConsumer<DefaultMessage>
{
    public Task Consume(ConsumeContext<DefaultMessage> context)
    {
        if (string.IsNullOrEmpty(context.Message.Content))
            throw new InvalidOperationException();
        Console.WriteLine($"[{context.Message.MessageId}] {context.Message.Content}");
        return Task.CompletedTask;
    }
}