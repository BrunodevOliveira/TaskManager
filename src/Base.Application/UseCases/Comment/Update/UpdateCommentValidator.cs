using Base.Communication.Requests;
using Base.Exception;
using FluentValidation;

namespace Base.Application.UseCases.Comment.Update;

public class UpdateCommentValidator : AbstractValidator<RequestUpdateCommentJson>
{
    public UpdateCommentValidator()
    {
        RuleFor(x => x.Text)
            .NotEmpty()
            .WithMessage(ResourceErrorMessages.COMMENT_TEXT_REQUIRED);
    }
}