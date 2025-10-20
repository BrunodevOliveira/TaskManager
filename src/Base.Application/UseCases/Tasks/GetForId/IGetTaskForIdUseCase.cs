using Base.Communication.Responses;

namespace Base.Application.UseCases.Tasks.GetForId;

public interface IGetTaskForIdUseCase
{
    Task<ResponseTaskJson> Execute(Guid taskId);
}