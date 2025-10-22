using Base.Communication.Enums;

namespace Base.Communication.Requests;

public class RequestTaskJson
{
    public string Title { get; set; } =  string.Empty;
    public string Description { get; set; } = string.Empty;
    public StatusType? Status { get; set; }
    public DateTime? DueDate { get; set; }
    public PriorityType? Priority { get; set; }
}