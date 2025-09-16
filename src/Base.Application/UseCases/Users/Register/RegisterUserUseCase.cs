using AutoMapper;
using Base.Application.Security.Cryptography;
using Base.Communication.Requests;
using Base.Communication.Response;
using Base.Domain.Entities;
using Base.Domain.Repositories;
using Base.Domain.Repositories.User;
using Base.Exception;
using Base.Exception.ExceptionBase;

namespace Base.Application.UseCases.Users.Register;

public class RegisterUserUseCase : IRegisterUserUseCase
{
    private readonly IUserRepository _repository;
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordEncrypter _passwordEncrypter;

    public RegisterUserUseCase(IUserRepository repository, IMapper mapper, IUnitOfWork unitOfWork,
        IPasswordEncrypter passwordEncrypter)
    {
        _repository = repository;
        _mapper = mapper;
        _unitOfWork = unitOfWork;
        _passwordEncrypter = passwordEncrypter;
    }


    public async Task<ResponseRegisterUserJson> Execute(RequestRegisterUserJson request)
    {
        ValidateFormat(request); //Valida o formato com FluentValidation
        await ValidateBusiness(request); //Valida regras do negócio

        var entity = _mapper.Map<User>(request);
        entity.Password = _passwordEncrypter.Encrypt(request.Password);
        
        await _repository.Add(entity);
        await _unitOfWork.Commit();

        return _mapper.Map<ResponseRegisterUserJson>(entity);
    }

    private void ValidateFormat(RequestRegisterUserJson request)
    {
        var validator = new RegisterUserValidator();
        var result = validator.Validate(request);

        if (result.IsValid) return;

        var errorMessages = result.Errors.Select(x => x.ErrorMessage).ToList();

        throw new ErrorOnValidationException(errorMessages);
    }

    private async System.Threading.Tasks.Task ValidateBusiness(RequestRegisterUserJson request)
    {
        var emailExists = await _repository.DoesEmailExist(request.Email);

        if (emailExists)
        {
            throw new ErrorOnValidationException(
                [ResourceErrorMessages.EMAIL_ALREADY_IN_USE]
            );
        }
    }
}