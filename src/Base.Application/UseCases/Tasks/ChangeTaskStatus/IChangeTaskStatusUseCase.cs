using Base.Communication.Enums;
namespace Base.Application.UseCases.Tasks.ChangeTaskStatus;

public interface IChangeTaskStatusUseCase
{
    Task Execute(Guid taskId, Guid userId, StatusType newStatus);
}