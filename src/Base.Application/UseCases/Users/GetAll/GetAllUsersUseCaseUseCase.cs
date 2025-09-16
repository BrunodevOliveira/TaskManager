using AutoMapper;
using Base.Communication.Response;
using Base.Domain.Repositories;
using Base.Domain.Repositories.User;

namespace Base.Application.UseCases.Users.GetAll;

public class GetAllUsersUseCaseUseCase : IGetAllUsersUseCase
{
    private readonly IUserRepository _repository;
    private readonly IMapper _mapper;

    public GetAllUsersUseCaseUseCase(IUserRepository repository, IMapper mapper, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _mapper = mapper;
    }


    public async Task<ResponseAllUsersJson> Execute()
    {
        var userEntities = await _repository.GetAll();

        return new ResponseAllUsersJson
        {
            Users = _mapper.Map<List<ResponseUserJson>>(userEntities)
        };
    }
}