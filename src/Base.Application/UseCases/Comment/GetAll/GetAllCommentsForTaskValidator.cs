using Base.Communication.Requests;
using Base.Exception;
using FluentValidation;

namespace Base.Application.UseCases.Comment.GetAll;

public class GetAllCommentsForTaskValidator : AbstractValidator<RequestAllCommentsForTaskJson>
{
    public GetAllCommentsForTaskValidator()
    {
        RuleFor(x => x.TaskId)
            .NotEmpty()
            .WithMessage(ResourceErrorMessages.COMMENT_TASKID_REQUIRED);
    }
}