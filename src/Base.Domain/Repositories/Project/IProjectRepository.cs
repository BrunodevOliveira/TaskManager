namespace Base.Domain.Repositories.Project;
using Entities;

public interface IProjectRepository
{
    System.Threading.Tasks.Task Add(Project project);
    System.Threading.Tasks.Task<List<Project>> GetAll();
    
    System.Threading.Tasks.Task<bool> DoesProjectExist(Guid projectId);
}