using AutoMapper;
using Base.Communication.Responses;
using Base.Domain.Repositories.Task;
using Base.Exception;
using Base.Exception.ExceptionBase;

namespace Base.Application.UseCases.Tasks.GetForId;

public class GetTaskForIdUseCase : IGetTaskForIdUseCase
{
    private readonly ITaskRepository _repository;
    private readonly IMapper _mapper;

    public GetTaskForIdUseCase(ITaskRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<ResponseTaskJson> Execute(Guid taskId)
    {
        if (taskId == Guid.Empty) throw new ErrorOnValidationException([ResourceErrorMessages.TASK_ID_REQUIRED]);
        
        var taskExist = await _repository.DoesTaskExist(taskId);
        
        if(!taskExist) throw new NotFoundException(ResourceErrorMessages.TASK_NOT_FOUND);

        var taskEntity = await _repository.GetTaskForId(taskId);
        
        return _mapper.Map<ResponseTaskJson>(taskEntity);
    }
}