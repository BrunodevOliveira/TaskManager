using AutoMapper;
using Base.Communication.Requests;
using Base.Communication.Response;
using Base.Domain.Repositories;
using Base.Domain.Repositories.Project;
using Base.Exception.ExceptionBase;

namespace Base.Application.UseCases.Projects.Create;

public class CreateProjectUseCase : ICreateProjectUseCase
{
    private readonly IProjectRepository _projectRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CreateProjectUseCase(IProjectRepository projectRepository, IUnitOfWork unitOfWork, IMapper mapper)
    {
        _projectRepository = projectRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    
    public async Task<ResponseProjectJson> Execute(RequestCreateProjectJson request)
    {
        ValidateFormat(request);
        var project = _mapper.Map<Domain.Entities.Project>(request);
        
        await _projectRepository.Add(project);
        await _unitOfWork.Commit();
        
        return _mapper.Map<ResponseProjectJson>(project);
    }

    private void ValidateFormat(RequestCreateProjectJson request)
    {
        var validator = new CreateProjectValidator();
        var result = validator.Validate(request);
        
        if(result.IsValid) return;
        
        var errorMessages = result.Errors.Select(x => x.ErrorMessage).ToList();

        throw new ErrorOnValidationException(errorMessages);
    }

 
}