using AutoMapper;
using Base.Communication.Requests;
using Base.Communication.Response;
using Base.Communication.Responses;
using Base.Domain.Repositories.Comment;
using Base.Domain.Repositories.Task;
using Base.Exception;
using Base.Exception.ExceptionBase;

namespace Base.Application.UseCases.Comment.GetAll;

public class GetAllCommentsForTaskUseCaseUseCase : IGetAllCommentsForTaskUseCase
{
    private readonly ICommentRepository _commentRepository;
    private readonly ITaskRepository _taskRepository;
    private readonly IMapper _mapper;

    public GetAllCommentsForTaskUseCaseUseCase(ICommentRepository commentRepository, IMapper mapper, ITaskRepository taskRepository)
    {
        _commentRepository = commentRepository;
        _mapper = mapper;
        _taskRepository = taskRepository;
    }
    
    public async Task<ResponseAllCommentsForTaskJson> Execute(RequestAllCommentsForTaskJson request)
    {
        ValidateFormat(request);
        await ValidateBusiness(request);
        
        var response = await _commentRepository.GetAllForTask(request.TaskId);

        return new ResponseAllCommentsForTaskJson
        {
            Comments = _mapper.Map<List<ResponseCommentJson>>(response)
        };
    }

    private void ValidateFormat(RequestAllCommentsForTaskJson request)
    {
        var validator = new GetAllCommentsForTaskValidator();
        var validationResult = validator.Validate(request);

        if (validationResult.IsValid) return;

        var errorMessages = validationResult.Errors.Select(x => x.ErrorMessage).ToList();
        
        throw new ErrorOnValidationException(errorMessages);
    }
    
    private async Task ValidateBusiness(RequestAllCommentsForTaskJson request)
    {
        var taskExists = await _taskRepository.DoesTaskExist(request.TaskId);
        if (!taskExists)
        {
            throw new ErrorOnValidationException([ResourceErrorMessages.TASK_NOT_FOUND]);
        }
    }

 
}