using Base.Communication.Enums;

namespace Base.Communication.Response;

public class ResponseShortTaskJson
{
    public Guid Id { get; set; }
    public string Title { get; set; } =  string.Empty;
    public StatusType Status { get; set; }
}