using Base.Communication.Requests;

namespace Base.Application.UseCases.Comment.Update;

public interface IUpdateCommentUseCase
{
    Task Execute(Guid userId, Guid commentId, RequestUpdateCommentJson request);
}