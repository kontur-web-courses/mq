using MassTransit;
using Models;

namespace Producer;

public class MyPublisher(ISendEndpointProvider sendEndpointProvider)
{
    public async Task Publish(string content, CancellationToken cancellationToken = default)
    {
        var endpoint = await sendEndpointProvider.GetSendEndpoint(new Uri("queue:my-queue"));
        await endpoint.Send(new MyMessage
        {
            MessageId = Guid.NewGuid(),
            Content = content
        }, cancellationToken);
    }
}
