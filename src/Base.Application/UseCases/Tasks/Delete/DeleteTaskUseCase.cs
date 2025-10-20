using Base.Domain.Enums;
using Base.Domain.Repositories;
using Base.Domain.Repositories.Task;
using Base.Exception;
using Base.Exception.ExceptionBase;

namespace Base.Application.UseCases.Tasks.Delete;

public class DeleteTaskUseCase : IDeleteTaskUseCase
{
    private readonly ITaskRepository _taskRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteTaskUseCase(ITaskRepository taskRepository, IUnitOfWork unitOfWork)
    {
        _taskRepository = taskRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Execute(Guid taskId)
    {
        await ValidateBusiness(taskId);
        await _taskRepository.Delete(taskId);
        await _unitOfWork.Commit();
    }
    private async Task ValidateBusiness(Guid taskId)
    {
        if (taskId == Guid.Empty) throw new ErrorOnValidationException([ResourceErrorMessages.TASK_ID_REQUIRED]);
        
        var taskEntity = await _taskRepository.GetTaskForId(taskId);
        
        if(taskEntity == null) throw new NotFoundException(ResourceErrorMessages.TASK_NOT_FOUND);

        if (taskEntity.Status == StatusType.Done)
        {
            throw new ErrorOnValidationException([ResourceErrorMessages.TASK_CANNOT_BE_DELETED]);
        }
    }
}