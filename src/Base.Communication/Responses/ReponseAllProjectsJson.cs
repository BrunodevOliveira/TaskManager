using Base.Communication.Responses;

namespace Base.Communication.Response;

public class ReponseAllProjectsJson
{
    public List<ResponseShortProjectJson> Projects { get; set; } = [];
}