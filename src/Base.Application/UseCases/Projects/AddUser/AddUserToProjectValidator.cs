using Base.Exception;
using FluentValidation;

namespace Base.Application.UseCases.Projects.AddUser;

public class AddUserToProjectValidator : AbstractValidator<AddUserToProjectRequest>
{
    public AddUserToProjectValidator()
    {
        RuleFor(request => request.UserId).NotEmpty().WithMessage(ResourceErrorMessages.USER_ID_REQUIRED);
        RuleFor(request => request.ProjectId).NotEmpty().WithMessage(ResourceErrorMessages.PROJECT_ID_REQUIRED);
    }
}