using MassTransit;
using Models;

public sealed class MyPublisher
{
    private readonly ISendEndpointProvider _sendEndpointProvider;

    public MyPublisher(ISendEndpointProvider sendEndpointProvider)
    {
        _sendEndpointProvider = sendEndpointProvider;
    }

    public async Task Publish(string content, CancellationToken cancellationToken)
    {
        var sendEndpoint = await _sendEndpointProvider.GetSendEndpoint(new Uri("queue:my-queue"));
        await sendEndpoint.Send(new MyMessage
        {
            MessageId = Guid.NewGuid(),
            Content = content
        }, cancellationToken);
    }
}
