using Base.Communication.Requests;
using Base.Exception;
using FluentValidation;

namespace Base.Application.UseCases.Comment.Delete;

public class DeleteCommentValidator : AbstractValidator<RequestDeleteComment>
{
    public DeleteCommentValidator()
    {
        RuleFor(x => x.UserId).NotEmpty().WithMessage(ResourceErrorMessages.USER_ID_REQUIRED);
        RuleFor(x => x.CommentId).NotEmpty().WithMessage(ResourceErrorMessages.COMMENT_ID_REQUIRED);
    }
}