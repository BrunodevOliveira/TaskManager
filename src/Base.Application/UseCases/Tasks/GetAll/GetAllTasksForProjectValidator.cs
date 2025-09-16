using Base.Communication.Requests;
using Base.Exception;
using FluentValidation;

namespace Base.Application.UseCases.Tasks.GetAll;

public class GetAllTasksForProjectValidator : AbstractValidator<RequestAllTaskForProjectJson>
{
    public GetAllTasksForProjectValidator()
    {
        RuleFor(x => x.ProjectId)
            .NotEmpty()
            .WithMessage(ResourceErrorMessages.TASK_PROJECTID_REQUIRED);
    }
}