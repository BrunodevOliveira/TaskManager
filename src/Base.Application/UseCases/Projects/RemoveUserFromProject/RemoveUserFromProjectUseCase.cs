using Base.Application.UseCases.Projects.RemoveUserOfProject;
using Base.Domain.Entities;
using Base.Domain.Repositories;
using Base.Domain.Repositories.Project;
using Base.Domain.Repositories.User;
using Base.Exception;
using Base.Exception.ExceptionBase;
using Task = System.Threading.Tasks.Task;

namespace Base.Application.UseCases.Projects.RemoveUserFromProject;

public class RemoveUserFromProjectUseCase :  IRemoveUserFromProjectUseCase
{
    private readonly IProjectRepository _projectRepository;
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork  _unitOfWork;

    public RemoveUserFromProjectUseCase(IProjectRepository projectRepository, IUserRepository userRepository, IUnitOfWork unitOfWork)
    {
        _projectRepository = projectRepository;
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
    }
    

    public async Task Execute(Guid projectId, Guid userId)
    {
        ValidateRequest(projectId, userId);
        var projectUser =  await ValidateBusiness(projectId, userId);
        
        // Efetua o soft delete
        projectUser.IsActive = false;
         _projectRepository.RemoveUserFromProject(projectUser);
        
        await _unitOfWork.Commit();
    }
    
    private async Task<ProjectUser> ValidateBusiness(Guid projectId, Guid userId)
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
        
        var projectUser = await _projectRepository.GetProjectUser(projectId, userId);
          
        // Verificamos se a associação existe E se ela já está ativa
        if (projectUser is null || projectUser.IsActive == false)
        {
            throw new NotFoundException(ResourceErrorMessages.PROJECT_USER_NOT_FOUND);
        }

        return projectUser;
    }
    
    private void  ValidateRequest(Guid projectId, Guid userId)
    {
        var request = new RemoveUserFromProjectRequest(projectId, userId);
        var validator = new RemoveUserFromProjectValidator();
        var result = validator.Validate(request);
        
        if(result.IsValid) return;
        var errorMessages = result.Errors.Select(x => x.ErrorMessage).ToList();
        
        throw new ErrorOnValidationException(errorMessages);
    }
}