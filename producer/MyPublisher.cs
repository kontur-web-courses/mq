using MassTransit;
using Models;

namespace Producer;

public class MyPublisher
{
    public const string QueueName = "my-queue";

    private readonly ISendEndpointProvider _sendEndpointProvider;

    public MyPublisher(ISendEndpointProvider sendEndpointProvider)
    {
        _sendEndpointProvider = sendEndpointProvider;
    }

    public async Task Publish(string content)
    {
        var sendEndpoint = await _sendEndpointProvider.GetSendEndpoint(new Uri($"queue:{QueueName}"));
        await sendEndpoint.Send(new MyMessage { MessageId = Guid.NewGuid(), Content = content });
    }
}
