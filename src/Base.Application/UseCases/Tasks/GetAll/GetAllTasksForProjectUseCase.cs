using AutoMapper;
using Base.Communication.Requests;
using Base.Communication.Response;
using Base.Communication.Responses;
using Base.Domain.Repositories.Task;
using Base.Domain.Repositories.Project;
using Base.Exception;
using Base.Exception.ExceptionBase;

namespace Base.Application.UseCases.Tasks.GetAll;

public class GetAllTasksForProjectUseCase : IGetAllTasksForProjectUseCase
{
    private readonly ITaskRepository _repository;
    private readonly IProjectRepository _projectRepository; // Adicionado
    private readonly IMapper _mapper;

    public GetAllTasksForProjectUseCase(ITaskRepository repository, IMapper mapper, IProjectRepository projectRepository)
    {
        _repository = repository;
        _mapper = mapper;
        _projectRepository = projectRepository;
    }


    public async Task<ResponseAllTaskForProjectJson> Execute(Guid projectId)
    {
        if (projectId == Guid.Empty)
        {
            throw new ErrorOnValidationException([ResourceErrorMessages.TASK_PROJECTID_REQUIRED]);
        }
        await ValidateBusiness(projectId);
        
        var tasksForProject = await  _repository.GetAllForProject(projectId);


        return new ResponseAllTaskForProjectJson
        {
            Tasks = _mapper.Map<List<ResponseShortTaskJson>>(tasksForProject)
        };
    }

    private void ValidateFormat(Guid projectId)
    {
        var validator = new GetAllTasksForProjectValidator();
        var result = validator.Validate(projectId);
        
        if(result.IsValid) return;
        
        var errorMessages = result.Errors.Select(x => x.ErrorMessage).ToList();
        
        throw new ErrorOnValidationException(errorMessages);
    }

    private async Task ValidateBusiness(Guid projectId)
    {
        var projectExists = await _projectRepository.DoesProjectExist(projectId);

        if (!projectExists)
        {
            throw new ErrorOnValidationException([ResourceErrorMessages.TASK_PROJECT_NOT_FOUND]);
        }
    }

}