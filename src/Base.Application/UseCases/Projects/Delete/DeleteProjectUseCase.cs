using Base.Domain.Repositories;
using Base.Domain.Repositories.Project;
using Base.Exception;
using Base.Exception.ExceptionBase;

namespace Base.Application.UseCases.Projects.Delete;

public class DeleteProjectUseCase : IDeleteProjectUseCase
{
    private readonly IProjectRepository _projectRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteProjectUseCase(IProjectRepository projectRepository, IUnitOfWork unitOfWork)
    {
        _projectRepository = projectRepository;
        _unitOfWork = unitOfWork;
    }


    public async Task Execute(Guid idProject)
    {
        await Validate(idProject);
        
        await _projectRepository.Delete(idProject);
        await _unitOfWork.Commit();
    }

    private async Task Validate(Guid idProject)
    {
        if (idProject == Guid.Empty) throw new ErrorOnValidationException([ResourceErrorMessages.PROJECT_ID_REQUIRED]);
        
        var projectExist = await _projectRepository.DoesProjectExist(idProject);
        
        if (!projectExist) throw new NotFoundException(ResourceErrorMessages.PROJECT_NOT_FOUND);
    }
}