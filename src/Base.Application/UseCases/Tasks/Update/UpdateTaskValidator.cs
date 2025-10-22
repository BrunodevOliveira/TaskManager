using Base.Communication.Requests;
using Base.Exception;
using FluentValidation;

namespace Base.Application.UseCases.Tasks.Update;

public class UpdateTaskValidator : AbstractValidator<RequestTaskJson>
{
    public UpdateTaskValidator()
    {
        //## não preciso dessas validações já que só serão enviados caso aja alguma modificação nos seus valores salvos no bd
        // RuleFor(x => x.Title)
        //     .NotEmpty().WithMessage(ResourceErrorMessages.TASK_TITLE_REQUIRED)
        //     .When(x => x.Title is not null);
        
        // RuleFor(x => x.Description)
        //     .NotEmpty().WithMessage(ResourceErrorMessages.PROJECT_DESCRIPTION_REQUIRED)
        //     .When(x => x.Description is not null);

        RuleFor(x => x.Status)
            .IsInEnum().WithMessage(ResourceErrorMessages.TASK_STATUS_INVALID)
            .When(x => x.Status.HasValue);
        
        RuleFor(x => x.Priority)
            .IsInEnum().WithMessage(ResourceErrorMessages.TASK_PRIORITY_INVALID)
            .When(x => x.Priority.HasValue); 
        
        RuleFor(x => x.DueDate)
            .GreaterThanOrEqualTo(DateTime.UtcNow.Date)
            .WithMessage(ResourceErrorMessages.TASK_DUEDATE_INVALID)
            .When(x => x.DueDate.HasValue);
    }
}