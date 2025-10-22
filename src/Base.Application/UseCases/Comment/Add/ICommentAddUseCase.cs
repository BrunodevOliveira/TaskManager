using Base.Communication.Requests;
using Base.Communication.Response;
using Base.Communication.Responses;

namespace Base.Application.UseCases.Comment.Add;

public interface ICommentAddUseCase
{
    Task<ResponseCommentJson> Execute(RequestAddCommentJson request);
}