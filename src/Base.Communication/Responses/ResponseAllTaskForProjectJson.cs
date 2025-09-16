using Base.Communication.Response;

namespace Base.Communication.Responses;

public class ResponseAllTaskForProjectJson
{
    public List<ResponseTaskJson> Tasks { get; set; } = [];
}