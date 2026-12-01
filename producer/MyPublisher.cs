using MassTransit;
using Models;

namespace producer;

public class MyPublisher(ISendEndpointProvider sendEndpointProvider)
{
    private readonly ISendEndpointProvider sendEndpointProvider = sendEndpointProvider;

    public async Task Publish(string content)
    {
        var publishEndpoint = await sendEndpointProvider.GetSendEndpoint(new Uri("queue:my-queue"));
        await publishEndpoint.Send(new MyMessage { MessageId = Guid.NewGuid(), Content = content });
    }
}
