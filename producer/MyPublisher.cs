using MassTransit;
using Models;

namespace producer;

public class MyPublisher(ISendEndpointProvider sendEndpointProvider)
{
    public async Task Publish(string content)
    {
        var sendEndpoint = await sendEndpointProvider.GetSendEndpoint(new Uri("queue:my-queue"));
        await sendEndpoint.Send(new MyMessage { MessageId = Guid.NewGuid(), Content = content });
    }
}
