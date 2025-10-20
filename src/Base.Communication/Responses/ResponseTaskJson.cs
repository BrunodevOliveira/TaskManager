using Base.Communication.Enums;
using Base.Communication.Response;

namespace Base.Communication.Responses;

public class ResponseTaskJson
{
    public Guid Id { get; set; }
    public string Title { get; set; } =  string.Empty;
    public StatusType Status { get; set; }
    public DateTime? DueDate { get; set; }
    public PriorityType Priority { get; set; }

    public List<ResponseCommentJson> Comments { get; set; } = [];
}