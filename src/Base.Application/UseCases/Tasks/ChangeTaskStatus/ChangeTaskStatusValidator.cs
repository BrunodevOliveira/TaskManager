using Base.Communication.Requests;
using Base.Exception;
using FluentValidation;

namespace Base.Application.UseCases.Tasks.ChangeTaskStatus;

public class ChangeTaskStatusValidator : AbstractValidator<RequestChangeTaskStatusJson>
{
    public ChangeTaskStatusValidator()
    {
        RuleFor(x => x.TaskId)
            .NotEmpty()
            .WithMessage(ResourceErrorMessages.TASK_ID_REQUIRED);
        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage(ResourceErrorMessages.USER_ID_REQUIRED);
        RuleFor(x => x.Status)
            .NotEmpty()
            .IsInEnum().WithMessage(ResourceErrorMessages.TASK_STATUS_INVALID);
    }
}