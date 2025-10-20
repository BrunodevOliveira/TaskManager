using Base.Domain.Repositories;
using Base.Domain.Repositories.Project;
using Base.Domain.Repositories.Task;
using Base.Domain.Repositories.User;
using Base.Exception;
using Base.Exception.ExceptionBase;

namespace Base.Application.UseCases.Tasks.AssignUserToTask;

public class AssignUserToTaskUseCase : IAssignUserToTaskUseCase
{
    private readonly ITaskRepository _taskRepository;
    private readonly IUserRepository _userRepository;
    private readonly IProjectRepository _projectRepository;
    private readonly IUnitOfWork _unitOfWork;

    public AssignUserToTaskUseCase(ITaskRepository taskRepository, IUnitOfWork unitOfWork, IUserRepository userRepository, IProjectRepository projectRepository)
    {
        _taskRepository = taskRepository;
        _unitOfWork = unitOfWork;
        _userRepository = userRepository;
        _projectRepository = projectRepository;
    }


    public async Task Execute(Guid taskId, Guid userIdToAssign)
    {
        if (taskId == Guid.Empty) throw new ErrorOnValidationException([ResourceErrorMessages.TASK_ID_REQUIRED]);
        if (userIdToAssign == Guid.Empty) throw new ErrorOnValidationException([ResourceErrorMessages.USER_ID_REQUIRED]);
        
        var taskEntity = await _taskRepository.GetTaskForId(taskId);
        if(taskEntity == null) throw new NotFoundException(ResourceErrorMessages.TASK_NOT_FOUND);
        
        await ValidateBusiness(taskEntity, userIdToAssign);
        
        taskEntity.UserId = userIdToAssign;

        await _unitOfWork.Commit();
    }

    private async Task ValidateBusiness(Domain.Entities.Task task, Guid userIdToAssign)
    {
        var userExist = await _userRepository.DoesUserExist(userIdToAssign);
        if(!userExist) throw new NotFoundException(ResourceErrorMessages.USER_NOT_FOUND);
        
        var userIsMember = await _projectRepository.IsUserMemberOfProject(task.ProjectId, userIdToAssign);

        if (!userIsMember) throw new ErrorOnValidationException([ResourceErrorMessages.USER_DOES_NOT_BELONG_TO_THE_PROJECT]);
    }
}