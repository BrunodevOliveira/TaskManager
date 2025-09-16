using Base.Communication.Response;

namespace Base.Application.UseCases.Projects.GetAll;

public interface IGetAllProjectsUseCase
{
    System.Threading.Tasks.Task<ReponseAllProjectsJson> Execute();
}