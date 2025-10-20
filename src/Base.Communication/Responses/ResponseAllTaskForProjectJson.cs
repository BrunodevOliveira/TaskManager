using Base.Communication.Response;

namespace Base.Communication.Responses;

public class ResponseAllTaskForProjectJson
{
    public List<ResponseShortTaskJson> Tasks { get; set; } = [];
}