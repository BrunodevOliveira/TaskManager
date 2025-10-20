using Base.Communication.Enums;

namespace Base.Communication.Requests;

public class RequestChangeTaskStatusJson
{
    public Guid TaskId { get; set; }
    public Guid UserId { get; set; }
    public StatusType Status { get; set; }
}