using AutoMapper;
using Base.Communication.Requests;
using Base.Communication.Response;
using Base.Domain.Repositories;
using Base.Domain.Repositories.Project;
using Base.Domain.Repositories.Task;
using Base.Exception;
using Base.Exception.ExceptionBase;

namespace Base.Application.UseCases.Tasks.Add;

public class AddTaskUseCase : IAddTaskUseCase
{
    private readonly ITaskRepository _repository;
    private readonly IProjectRepository _projectRepository;
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;

    public AddTaskUseCase(ITaskRepository taskRepository, IMapper mapper, IUnitOfWork unitOfWork,
        IProjectRepository projectRepository)
    {
        _repository = taskRepository;
        _mapper = mapper;
        _unitOfWork = unitOfWork;
        _projectRepository = projectRepository;
    }

    public async Task<ResponseShortTaskJson> Execute(RequestAddTaskJson request)
    {
        ValidateFormat(request);
        await ValidateBusiness(request);
        
        var entity = _mapper.Map<Domain.Entities.Task>(request);

        await _repository.Add(entity); //Adicionar a nova entidade ao repositório e comitar a transação
        await _unitOfWork.Commit();

        return _mapper.Map<ResponseShortTaskJson>(entity);
    }


    private async Task ValidateBusiness(RequestAddTaskJson request)
    {
        var projectExists = await _projectRepository.DoesProjectExist(request.ProjectId);
        if (!projectExists)
        {
            throw new NotFoundException(ResourceErrorMessages.PROJECT_NOT_FOUND);
        }
    }

    private void ValidateFormat(RequestAddTaskJson request)
    {
        var validator = new TaskAddValidator();
        var result = validator.Validate(request);

        if (result.IsValid) return;

        var errorMessages = result.Errors.Select(x => x.ErrorMessage).ToList();

        throw new ErrorOnValidationException(errorMessages);
    }
}