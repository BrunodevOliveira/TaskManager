using Base.Communication.Requests;
using Base.Communication.Response;

namespace Base.Application.UseCases.Projects.Create;

public interface ICreateProjectUseCase
{
    System.Threading.Tasks.Task<ResponseProjectJson> Execute(RequestCreateProjectJson request);
}