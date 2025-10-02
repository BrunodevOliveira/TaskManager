using Base.Communication.Requests;

namespace Base.Application.UseCases.Projects.Delete;

public interface IDeleteProjectUseCase
{
    Task Execute(Guid idProject);
}