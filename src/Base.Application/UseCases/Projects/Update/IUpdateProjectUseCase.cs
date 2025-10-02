using Base.Communication.Requests;
using Base.Communication.Response;

namespace Base.Application.UseCases.Projects.Update;

public interface IUpdateProjectUseCase
{
    Task<ResponseProjectJson> Execute(Guid idProject, RequestProjectJson project);
}