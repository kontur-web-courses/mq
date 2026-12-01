using MassTransit;
using Models;

public class MyPublisher(ISendEndpointProvider sendEndpointProvider)
{
    public async Task Publish(string content)
    {
        var endpoint = await sendEndpointProvider
            .GetSendEndpoint(new Uri("queue:my-queue"));

        var message = new MyMessage
        {
            MessageId = Guid.NewGuid(),
            Content = content
        };

        await endpoint.Send(message);
    }
}