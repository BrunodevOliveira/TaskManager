using AutoMapper;
using Base.Communication.Response;
using Base.Domain.Repositories.User;
using Base.Exception;
using Base.Exception.ExceptionBase;

namespace Base.Application.UseCases.Users.GetForId;

public class GetUserForIdUseCase : IGetUserForIdUseCase
{
    private readonly IUserRepository _repository;
    private readonly IMapper _mapper;
    
    public GetUserForIdUseCase(IMapper mapper, IUserRepository repository)
    {
        _mapper = mapper;
        _repository = repository;
    }
    
    public async Task<ResponseUserJson> Execute(Guid id)
    {
        if (id == Guid.Empty)
        {
            throw new ErrorOnValidationException([ResourceErrorMessages.USER_ID_REQUIRED]);
        }
        
        var userEntity = await _repository.GetById(id);

        if (userEntity == null)
        {
            // throw new ErrorOnValidationException([ResourceErrorMessages.USER_NOT_FOUND]);
            throw new NotFoundException(ResourceErrorMessages.USER_NOT_FOUND);
        }
        
        var userResponse = _mapper.Map<ResponseUserJson>(userEntity);
        return userResponse;
    }
}