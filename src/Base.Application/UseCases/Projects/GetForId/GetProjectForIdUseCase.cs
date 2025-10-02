using AutoMapper;
using Base.Communication.Response;
using Base.Domain.Entities;
using Base.Domain.Repositories.Project;
using Base.Exception;
using Base.Exception.ExceptionBase;

namespace Base.Application.UseCases.Projects.GetForId;

public class GetProjectForIdUseCase : IGetProjectForIdUseCase
{
    private readonly IProjectRepository  _projectRepository;
    private readonly IMapper _mapper;

    public GetProjectForIdUseCase(IProjectRepository projectRepository, IMapper mapper)
    {
        _projectRepository = projectRepository;
        _mapper = mapper;
    }
    
    public async Task<ResponseProjectJson> Execute(Guid id)
    {
        if (id == Guid.Empty)
        {
            throw new ErrorOnValidationException([ResourceErrorMessages.PROJECT_ID_REQUIRED]);
        }

        var projectEntity = await _projectRepository.GetForId(id);

        if (projectEntity == null)
        {
            throw new NotFoundException(ResourceErrorMessages.TASK_PROJECT_NOT_FOUND);
        }
        
        var project = _mapper.Map<ResponseProjectJson>(projectEntity);
        
        return project;
    }
}