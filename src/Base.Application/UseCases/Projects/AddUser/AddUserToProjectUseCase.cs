using Base.Domain.Entities;
using Base.Domain.Repositories;
using Base.Domain.Repositories.Project;
using Base.Domain.Repositories.User;
using Base.Exception;
using Base.Exception.ExceptionBase;
using Task = System.Threading.Tasks.Task;

namespace Base.Application.UseCases.Projects.AddUser;

public class AddUserToProjectUseCase : IAddUserToProjectUseCase
{
    private readonly IProjectRepository _projectRepository;
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;

    public AddUserToProjectUseCase(IProjectRepository projectRepository, IUnitOfWork unitOfWork, IUserRepository userRepository)
    {
        _projectRepository = projectRepository;
        _unitOfWork = unitOfWork;
        _userRepository = userRepository;
    }

    public async Task Execute(Guid projectId, Guid userId)
    {
        ValidateRequest(projectId, userId);
        await ValidateBusiness(projectId, userId);
        await _projectRepository.AddUserToProject(projectId, userId);
        
        await _unitOfWork.Commit();
    }
    
    private async Task ValidateBusiness(Guid projectId, Guid userId)
    {
        var projectExists = await _projectRepository.DoesProjectExist(projectId);  
        if (!projectExists)
        {
            throw new NotFoundException(ResourceErrorMessages.PROJECT_NOT_FOUND);
        }
        
        var userExists = await _userRepository.DoesUserExist(userId);
        if (!userExists)
        {
            throw new NotFoundException(ResourceErrorMessages.USER_NOT_FOUND);
        }
        
        var userIsAlreadyInProject = await _projectRepository.IsUserInProject(projectId, userId);
        if (userIsAlreadyInProject)
        {
            throw new ErrorOnValidationException([ResourceErrorMessages.PROJECT_USER_IS_ALREADY]);
        }
    }

    private void  ValidateRequest(Guid projectId, Guid userId)
    {
        var request = new AddUserToProjectRequest(projectId, userId);
        var validator = new AddUserToProjectValidator();
        var result = validator.Validate(request);
        
        if(result.IsValid) return;
        var errorMessages = result.Errors.Select(x => x.ErrorMessage).ToList();
        
        throw new ErrorOnValidationException(errorMessages);
    }
}