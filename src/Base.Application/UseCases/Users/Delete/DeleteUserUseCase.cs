using Base.Domain.Entities;
using Base.Domain.Repositories;
using Base.Domain.Repositories.User;
using Base.Exception;
using Base.Exception.ExceptionBase;
using Task = System.Threading.Tasks.Task;

namespace Base.Application.UseCases.Users.Delete;

public class DeleteUserUseCase : IDeleteUserUseCase
{
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteUserUseCase(IUserRepository userRepository, IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
    }
    
    public async Task Execute(Guid id)
    {
        await ValidateBusiness(id);

        await _userRepository.Delete(id);
        await _unitOfWork.Commit();
    }

    private async Task ValidateBusiness(Guid id)
    {
        if (id == Guid.Empty)
        {
            throw new ErrorOnValidationException([ResourceErrorMessages.USER_ID_REQUIRED]);
        }

        var user = await _userRepository.GetById(id);

        if (user is null)
        {
            throw new NotFoundException(ResourceErrorMessages.USER_NOT_FOUND);
        }

    }
}