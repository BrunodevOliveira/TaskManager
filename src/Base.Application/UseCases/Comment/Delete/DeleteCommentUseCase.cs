using Base.Communication.Requests;
using Base.Domain.Repositories;
using Base.Domain.Repositories.Comment;
using Base.Exception;
using Base.Exception.ExceptionBase;

namespace Base.Application.UseCases.Comment.Delete;

public class DeleteCommentUseCase : IDeleteCommentUseCase
{
    private readonly ICommentRepository _commentRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteCommentUseCase(ICommentRepository commentRepository, IUnitOfWork unitOfWork)
    {
        _commentRepository = commentRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Execute(Guid userId, Guid commentId)
    {
        ValidateRequest(userId, commentId);
        await ValidateBusiness(userId, commentId);
        
        await _commentRepository.Delete(commentId);
        await _unitOfWork.Commit();
    }

    private void ValidateRequest(Guid userId, Guid commentId)
    {
        var request = new RequestDeleteComment(userId, commentId);
        var validator = new DeleteCommentValidator();
        var result = validator.Validate(request);

        if (result.IsValid) return;
        
        var errorMessages = result.Errors.Select(e => e.ErrorMessage).ToList();
        throw new ErrorOnValidationException(errorMessages);
    }

    private async Task ValidateBusiness(Guid userId, Guid commentId)
    {
        var commentEntity = await _commentRepository.GetById(commentId);
        
        if(commentEntity is null) throw new NotFoundException(ResourceErrorMessages.COMMENT_NOT_FOUND);
        
        if(commentEntity.UserId != userId) throw new ErrorOnValidationException([ResourceErrorMessages.USER_CANNOT_DELETE_COMMENT]);
    }
}