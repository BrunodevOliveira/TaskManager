using Base.Communication.Requests;
using Base.Exception;
using FluentValidation;

namespace Base.Application.UseCases.Projects.Create;

public class CreateProjectValidator : AbstractValidator<RequestCreateProjectJson>
{
    public CreateProjectValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage(ResourceErrorMessages.PROJECT_NAME_REQUIRED);
        
        RuleFor(x => x.Description)
            .NotEmpty().WithMessage(ResourceErrorMessages.PROJECT_DESCRIPTION_REQUIRED);
    }
}