using Base.Communication.Requests;
using Base.Exception;
using FluentValidation;

namespace Base.Application.UseCases.Tasks.GetAll;

public class GetAllTasksForProjectValidator : AbstractValidator<Guid>
{
    public GetAllTasksForProjectValidator()
    {
        RuleFor(x => x)
            .NotEmpty()
            .WithMessage(ResourceErrorMessages.TASK_PROJECTID_REQUIRED);
    }
}