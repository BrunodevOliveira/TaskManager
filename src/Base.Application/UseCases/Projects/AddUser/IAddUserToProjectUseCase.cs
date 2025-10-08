namespace Base.Application.UseCases.Projects.AddUser;

public interface IAddUserToProjectUseCase
{
    Task Execute(Guid projectId, Guid userId);
}