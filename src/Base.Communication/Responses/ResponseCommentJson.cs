namespace Base.Communication.Responses;

public class ResponseCommentJson
{
    public string Text { get; set; } =   string.Empty;
    public Guid Id { get; set; }
    public Guid TaskId { get; set; }
}