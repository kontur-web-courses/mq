namespace Models;

public class MyMessage
{
    public Guid MessageId { get; init; }
    public required string Content { get; init; }
}
