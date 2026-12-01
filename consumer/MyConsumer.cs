using MassTransit;
using Models;

namespace consumer;

public class MyConsumer: IConsumer<Ikebana>
{
    public Task Consume(ConsumeContext<Ikebana> context)
    {
        Console.WriteLine($"[{context.Message.IkebanaId}] {context.Message.Description}");
        return Task.CompletedTask;
    }
}