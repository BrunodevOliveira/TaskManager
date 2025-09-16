using Base.Communication.Response;

namespace Base.Communication.Responses;

public class ResponseAllCommentsForTaskJson
{
    public List<ResponseCommentJson> Comments { get; set; } = [];
}