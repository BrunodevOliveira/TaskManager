using Base.Communication.Requests;
using FluentValidation;
using Base.Exception;

namespace Base.Application.UseCases.Users.Register;

public class RegisterUserValidator : AbstractValidator<RequestRegisterUserJson>
{
    public RegisterUserValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage(ResourceErrorMessages.USER_NAME_REQUIRED)
            .MaximumLength(50).WithMessage(ResourceErrorMessages.USER_NAME_MAX_LENGTH);
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage(ResourceErrorMessages.USER_EMAIL_REQUIRED)
            .EmailAddress().WithMessage(ResourceErrorMessages.USER_EMAIL_INVALID_FORMAT);
        RuleFor(x => x.Password)
            .NotEmpty().WithMessage(ResourceErrorMessages.USER_PASSWORD_REQUIRED)
            .MinimumLength(8).WithMessage(ResourceErrorMessages.USER_PASSWORD_MIN_LENGTH);
    }
}
