using Base.Communication.Requests;
using Base.Communication.Responses;

namespace Base.Application.UseCases.Tasks.Update;

public interface IUpdateTaskUseCase
{
    Task<ResponseTaskJson> Execute(Guid taskId, RequestTaskJson task);
}