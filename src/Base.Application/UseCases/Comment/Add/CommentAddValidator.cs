using Base.Communication.Requests;
using Base.Exception;
using FluentValidation;

namespace Base.Application.UseCases.Comment.Add;

public class CommentAddValidator : AbstractValidator<RequestAddCommentJson>
{
    public CommentAddValidator()
    {
        RuleFor(x => x.Text)
            .NotEmpty()
            .WithMessage(ResourceErrorMessages.COMMENT_TEXT_REQUIRED);

        RuleFor(x => x.TaskId)
            .NotEmpty()
            .WithMessage(ResourceErrorMessages.COMMENT_TASKID_REQUIRED);
    }
    
}