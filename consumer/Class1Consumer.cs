using MassTransit;
using Models;

public class Class1Consumer : IConsumer<Class1>
{
    public Task Consume(ConsumeContext<Class1> context)
    {
        Console.WriteLine($"[{context.Message.ID}] {context.Message.Name}");
        return Task.CompletedTask;
    }
}
