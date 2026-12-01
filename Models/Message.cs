using MassTransit;

namespace Models;

public class Message
{
    public Guid Id { get; set; }
    public string Text { get; set; } = null!;
}

public class MyPublisher
{
    private readonly ISendEndpointProvider _sendEndpointProvider;

    public MyPublisher(ISendEndpointProvider sendEndpointProvider)
    {
        _sendEndpointProvider = sendEndpointProvider;
    }

    public async Task Publish(string content)
    {
        var publishEndpoint = await _sendEndpointProvider.GetSendEndpoint(new Uri("queue:my-queue"));
        await publishEndpoint.Send(new Message { Id = Guid.NewGuid(), Text = content });
    }
}

public class MyConsumer: IConsumer<Message>
{
    public Task Consume(ConsumeContext<Message> context)
    {
        Console.WriteLine($"[{context.Message.Id}] {context.Message.Text}");
        return Task.CompletedTask;
    }
}
