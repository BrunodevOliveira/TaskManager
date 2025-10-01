using AutoMapper;
using Base.Communication.Requests;
using Base.Communication.Response;
using Base.Domain.Repositories;
using Base.Domain.Repositories.User;
using Base.Exception;
using Base.Exception.ExceptionBase;

namespace Base.Application.UseCases.Users.Put;

public class PutUserUseCase : IPutUserUseCase
{
    private readonly IUserRepository _repository;
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;
    
    public PutUserUseCase(IUserRepository repository, IMapper mapper, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _mapper = mapper;
        _unitOfWork = unitOfWork;
    }
    
    public async Task<ResponseUserJson> Execute(Guid id, RequestUserJson request)
    {
        ValidateFormat(request);
        var user = await _repository.GetById(id);
        
        if (user is null)
        {
            throw new NotFoundException(ResourceErrorMessages.USER_NOT_FOUND);
        }

        if (request.Email != user.Email)
        {
           await ValidateBusiness(request);
        }
        //Atualiza as propriedades da entidade em memória
        user.Email = request.Email;
        user.Name = request.Name;

        await _repository.Put(user); //Informa ao repositório que a entidade foi modificada
        await _unitOfWork.Commit(); //Salva as alterações no banco de dados
        
        return _mapper.Map<ResponseUserJson>(user); //Mapeia a entidade atualizada para o DTO de resposta
    }

    private void ValidateFormat(RequestUserJson user)
    {
        var validator = new PutUserValidator();
        var result = validator.Validate(user);

        if (result.IsValid) return;
        
        var erroMessages = result.Errors.Select(x => x.ErrorMessage).ToList();

        throw new ErrorOnValidationException(erroMessages);
    }
    
    private async System.Threading.Tasks.Task ValidateBusiness(RequestUserJson request)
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