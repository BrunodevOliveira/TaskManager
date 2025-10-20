using Base.Communication.Requests;
using Base.Communication.Response;

namespace Base.Application.UseCases.Tasks.Add;

public interface IAddTaskUseCase
{
    System.Threading.Tasks.Task<ResponseShortTaskJson> Execute(RequestAddTaskJson request);
}