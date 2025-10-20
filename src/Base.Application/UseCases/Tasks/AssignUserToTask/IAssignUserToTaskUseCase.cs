namespace Base.Application.UseCases.Tasks.AssignUserToTask;

public interface IAssignUserToTaskUseCase
{
    Task Execute(Guid taskId, Guid userIdToAssign);
}