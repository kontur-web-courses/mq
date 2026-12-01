namespace Models;

public class DefaultMessage
{
    public Guid MessageId { get; set; }
    public required string Content { get; set; }
}