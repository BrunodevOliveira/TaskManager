using Base.Communication.Requests;
// using Base.Domain.Enums;
using Base.Communication.Enums;
using Base.Domain.Repositories;
using Base.Domain.Repositories.Project;
using Base.Domain.Repositories.Task;
using Base.Domain.Repositories.User;
using Base.Exception;
using Base.Exception.ExceptionBase;

namespace Base.Application.UseCases.Tasks.ChangeTaskStatus;

public class ChangeTaskStatusUseCase : IChangeTaskStatusUseCase
{
    private readonly ITaskRepository _taskRepository;
    private readonly IUserRepository _userRepository;
    private readonly IProjectRepository _projectRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ChangeTaskStatusUseCase(ITaskRepository taskRepository, IUserRepository userRepository, IUnitOfWork unitOfWork, IProjectRepository projectRepository)
    {
        _taskRepository = taskRepository;
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
        _projectRepository = projectRepository;
    }
    
    public async Task Execute(Guid taskId, Guid userId, StatusType newStatus)
    {
        var requestForValidation = new RequestChangeTaskStatusJson
        {
            TaskId = taskId,
            UserId = userId,
            Status = newStatus
        };

        ValidateFormat(requestForValidation);
        var taskEntity = await ValidateBusiness(requestForValidation);
        
        taskEntity.Status = (Domain.Enums.StatusType)(int)newStatus;

        await _unitOfWork.Commit();
    }
    

    private async Task<Domain.Entities.Task> ValidateBusiness(RequestChangeTaskStatusJson request)
    {
        var taskEntity = await _taskRepository.GetTaskForId(request.TaskId);
        if(taskEntity == null) throw new NotFoundException(ResourceErrorMessages.TASK_NOT_FOUND);
        
        var userExist = await _userRepository.DoesUserExist(request.UserId);
        if(!userExist) throw new NotFoundException(ResourceErrorMessages.USER_NOT_FOUND);
        
        var userExistInProject = await _projectRepository.IsUserInProject(taskEntity.ProjectId, request.UserId);
        if(!userExistInProject) throw new ErrorOnValidationException([ResourceErrorMessages.USER_DOES_NOT_BELONG_TO_THE_PROJECT]);
        
        if(taskEntity.UserId != request.UserId) throw new ErrorOnValidationException([ResourceErrorMessages.USER_NOT_ASSIGN_TASK]);
        
        return taskEntity; 
    }

    private void ValidateFormat(RequestChangeTaskStatusJson request)
    {
        var validator = new ChangeTaskStatusValidator();
        var result = validator.Validate(request);

        if (result.IsValid) return;
        
        var erroMessages = result.Errors.Select(x => x.ErrorMessage).ToList();
        
        throw new ErrorOnValidationException(erroMessages);
    }
}