using Base.Communication.Requests;
using Base.Exception;
using FluentValidation;

namespace Base.Application.UseCases.Tasks.Add;

public class TaskAddValidator : AbstractValidator<RequestAddTaskJson>
{
    public TaskAddValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage(ResourceErrorMessages.TASK_TITLE_REQUIRED);
        
        RuleFor(x => x.Description)
            .NotEmpty().WithMessage(ResourceErrorMessages.TASK_DESCRIPTION_REQUIRED);
        
        RuleFor(x => x.DueDate)
            .GreaterThan(DateTime.UtcNow).When(x => x.DueDate.HasValue)
            .WithMessage(ResourceErrorMessages.TASK_DUEDATE_INVALID);
        
        RuleFor(x => x.Priority)
            .IsInEnum()
            .WithMessage(ResourceErrorMessages.TASK_PRIORITY_INVALID);

        RuleFor(x => x.ProjectId)
            .NotEmpty()
            .WithMessage(ResourceErrorMessages.TASK_PROJECTID_REQUIRED);

    }    
}