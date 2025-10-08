namespace Base.Application.UseCases.Projects.RemoveUserOfProject;

public interface IRemoveUserFromProjectUseCase
{
    Task Execute(Guid projectId, Guid userId);
}