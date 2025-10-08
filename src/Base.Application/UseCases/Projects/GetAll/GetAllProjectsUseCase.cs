using AutoMapper;
using Base.Communication.Response;
using Base.Communication.Responses;
using Base.Domain.Repositories.Project;

namespace Base.Application.UseCases.Projects.GetAll;

public class GetAllProjectsUseCase : IGetAllProjectsUseCase 
{
    private readonly IProjectRepository _projectRepository;
    private readonly IMapper _mapper;
    
    public GetAllProjectsUseCase(IProjectRepository projectRepository, IMapper mapper)
    {
        _projectRepository = projectRepository;
        _mapper = mapper;
    }
    
    public async Task<ReponseAllProjectsJson> Execute()
    {
        var projectsEntites = await _projectRepository.GetAll();

        return new ReponseAllProjectsJson
        {
            Projects = _mapper.Map<List<ResponseShortProjectJson>>(projectsEntites)
        };
    }
}