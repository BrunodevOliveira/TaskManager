namespace Base.Application.UseCases.Comment.Delete;

public interface IDeleteCommentUseCase
{
    Task Execute(Guid userId, Guid commentId);
}