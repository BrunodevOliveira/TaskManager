using Base.Communication.Responses;

namespace Base.Application.UseCases.Comment.GetById;

public interface IGetCommentByIdUseCase
{
    Task<ResponseCommentJson> Execute(Guid commentId);
}