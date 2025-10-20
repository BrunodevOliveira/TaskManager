namespace Base.Application.UseCases.Tasks.Delete;

public interface IDeleteTaskUseCase
{
    Task Execute(Guid taskId);
}