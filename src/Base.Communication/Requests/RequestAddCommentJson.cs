namespace Base.Communication.Requests;

public class RequestAddCommentJson
{
    public string Text { get; set; } =  string.Empty;
    public Guid TaskId { get; set; }
}