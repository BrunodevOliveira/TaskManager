using AutoMapper;
using Base.Communication.Requests;
using Base.Communication.Response;
using Base.Domain.Repositories;
using Base.Domain.Repositories.Project;
using Base.Exception;
using Base.Exception.ExceptionBase;

namespace Base.Application.UseCases.Projects.Update;

public class UpdateProjectUseCase :  IUpdateProjectUseCase
{
    private readonly IProjectRepository _projectRepository;
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateProjectUseCase(IProjectRepository projectRepository, IMapper mapper, IUnitOfWork unitOfWork)
    {
        _projectRepository = projectRepository;
        _mapper = mapper;
        _unitOfWork = unitOfWork;
    }


    public async Task<ResponseProjectJson> Execute(Guid idProject, RequestProjectJson request)
    {
        ValidateFormat(request);
        var project = await _projectRepository.GetForId(idProject);
        
        if(project == null) throw new NotFoundException(ResourceErrorMessages.PROJECT_NOT_FOUND);
        
        if(!string.IsNullOrWhiteSpace(request.Name)) project.Name = request.Name;
        if(!string.IsNullOrWhiteSpace(request.Description)) project.Description = request.Description;
        
        await _projectRepository.Update(project);
        await _unitOfWork.Commit();
        
        return _mapper.Map<ResponseProjectJson>(project);
    }

    private void ValidateFormat(RequestProjectJson request)
    {
        var validator = new UpdateProjectValidator();
        var result = validator.Validate(request);

        if(result.IsValid) return;

        var erroMessages = result.Errors.Select(x => x.ErrorMessage).ToList();

        throw new ErrorOnValidationException(erroMessages);

    }
}