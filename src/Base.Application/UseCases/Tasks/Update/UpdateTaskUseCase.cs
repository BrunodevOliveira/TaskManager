using AutoMapper;
using Base.Communication.Requests;
using Base.Communication.Responses;
using Base.Domain.Enums;
using Base.Domain.Repositories;
using Base.Domain.Repositories.Task;
using Base.Exception;
using Base.Exception.ExceptionBase;

namespace Base.Application.UseCases.Tasks.Update;

public class UpdateTaskUseCase : IUpdateTaskUseCase
{
    private readonly IMapper _mapper;
    private  readonly ITaskRepository _taskRepository;
    private  readonly IUnitOfWork _unitOfWork;

    public UpdateTaskUseCase(IMapper mapper, ITaskRepository taskRepository, IUnitOfWork unitOfWork)
    {
        _mapper = mapper;
        _taskRepository = taskRepository;
        _unitOfWork = unitOfWork;
    }


    public async Task<ResponseTaskJson> Execute(Guid taskId, RequestTaskJson request)
    {
        ValidateFormat(request);
        var task = await _taskRepository.GetTaskForId(taskId);
        if (task is null) throw new NotFoundException(ResourceErrorMessages.TASK_NOT_FOUND);

        if (task.Status == StatusType.Done)
        {
            throw new ErrorOnValidationException([ResourceErrorMessages.TASK_CANNOT_BE_UPDATED]);
        }
        
        _mapper.Map(request, task);
        
        await _taskRepository.Update(task);
        await _unitOfWork.Commit();
        
        return _mapper.Map<ResponseTaskJson>(task);
    }
    private void ValidateFormat(RequestTaskJson request)
    {
        var validator = new UpdateTaskValidator();
        var result = validator.Validate(request);

        if (result.IsValid) return;
        
        var errorMessages = result.Errors.Select(x => x.ErrorMessage).ToList();
        
        throw new ErrorOnValidationException(errorMessages);

    }
}