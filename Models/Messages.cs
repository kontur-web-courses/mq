namespace Models;

public class MyMessage(Guid messageId, string content)
{
    public Guid MessageId { get; init; } = messageId;
    public string? Content { get; init; } = content;

    public MyMessage() : this(Guid.NewGuid(), string.Empty) { }
}

