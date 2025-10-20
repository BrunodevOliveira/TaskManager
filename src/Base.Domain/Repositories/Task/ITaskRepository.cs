namespace Base.Domain.Repositories.Task;
using Entities;

public interface ITaskRepository
{
    System.Threading.Tasks.Task Add( Task task);
    System.Threading.Tasks.Task<List<Task>> GetAllForProject(Guid projectId);
    
    System.Threading.Tasks.Task<Task?> GetTaskForId(Guid projectId);
    
    System.Threading.Tasks.Task<bool> DoesTaskExist(Guid taskId);
    System.Threading.Tasks.Task Update(Task task);
    
    System.Threading.Tasks.Task Delete(Guid taskId);
}