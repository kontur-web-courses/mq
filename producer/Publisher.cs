using MassTransit;
using Models;

namespace producer;

public class Publisher(ISendEndpointProvider sendEndpointProvider)
{
    private readonly ISendEndpointProvider _sendEndpointProvider = sendEndpointProvider;

    public async Task Publish(string content)
    {
        var publishEndpoint = await _sendEndpointProvider.GetSendEndpoint(new Uri("queue:aboba-queue"));
        await publishEndpoint.Send(new AbobaMessage(content, 42));
    }
}
