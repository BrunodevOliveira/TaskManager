using Base.Communication.Requests;
using Base.Communication.Response;
using Base.Communication.Responses;

namespace Base.Application.UseCases.Tasks.GetAll;

public interface IGetAllTasksForProjectUseCase
{
    System.Threading.Tasks.Task<ResponseAllTaskForProjectJson> Execute(RequestAllTaskForProjectJson request);
}