using Base.Communication.Requests;
using Base.Domain.Repositories;
using Base.Domain.Repositories.Comment;
using Base.Exception;
using Base.Exception.ExceptionBase;

namespace Base.Application.UseCases.Comment.Update;

public class UpdateCommentUseCase : IUpdateCommentUseCase
{
    private readonly ICommentRepository  _commentRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateCommentUseCase(ICommentRepository commentRepository, IUnitOfWork unitOfWork)
    {
        _commentRepository = commentRepository;
        _unitOfWork = unitOfWork;
    }
    
    public async Task Execute(Guid userId, Guid commentId, RequestUpdateCommentJson request)
    {
        if (userId == Guid.Empty) throw new ErrorOnValidationException([ResourceErrorMessages.USER_ID_REQUIRED]);
        if (commentId == Guid.Empty) throw new ErrorOnValidationException([ResourceErrorMessages.COMMENT_ID_REQUIRED]);
        
        var commentEntity = await _commentRepository.GetById(commentId);
        if (commentEntity == null) throw new NotFoundException(ResourceErrorMessages.COMMENT_NOT_FOUND);
        
        if(commentEntity.UserId != userId) throw new ErrorOnValidationException([ResourceErrorMessages.USER_CANNOT_EDIT_COMMENT]);
        
        commentEntity.Text = request.Text;
        // await _commentRepository.Update(commentEntity); Change Tracker já rastreou a entidade e a marcou como modificada
        await _unitOfWork.Commit();
    }

    private void ValidateFormat(RequestUpdateCommentJson request)
    {
        var validator = new UpdateCommentValidator();
        var result = validator.Validate(request);

        if (!result.IsValid) return;
        
        var errorMessages = result.Errors.Select(e => e.ErrorMessage).ToList();
        throw new ErrorOnValidationException(errorMessages);

    }
}