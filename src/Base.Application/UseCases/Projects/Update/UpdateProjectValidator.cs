using Base.Communication.Requests;
using Base.Exception;
using FluentValidation;

namespace Base.Application.UseCases.Projects.Update;

public class UpdateProjectValidator : AbstractValidator<RequestProjectJson>
{
    public UpdateProjectValidator()
    {
        RuleFor(x => x.Name)
            //somente QUANDO (When) a propriedade Name não for nula.
            .NotEmpty().WithMessage(ResourceErrorMessages.PROJECT_NAME_REQUIRED) 
            .When(x => x.Name is not null);
        
        RuleFor(x => x.Description)
            // somente QUANDO (When) a propriedade Description não for nula.
            .NotEmpty().WithMessage(ResourceErrorMessages.PROJECT_DESCRIPTION_REQUIRED)
            .When(x => x.Description is not null);
    }
}