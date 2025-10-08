using Base.Exception;
using FluentValidation;

namespace Base.Application.UseCases.Projects.RemoveUserOfProject;

public class RemoveUserFromProjectValidator :  AbstractValidator<RemoveUserFromProjectRequest>
{
    public RemoveUserFromProjectValidator()
    {
        RuleFor(request => request.UserId).NotEmpty().WithMessage(ResourceErrorMessages.USER_ID_REQUIRED);
        RuleFor(request => request.ProjectId).NotEmpty().WithMessage(ResourceErrorMessages.PROJECT_ID_REQUIRED);
    }
}