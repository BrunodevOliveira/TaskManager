namespace Base.Domain.Repositories.Project;
using Entities;

public interface IProjectInterface
{
    System.Threading.Tasks.Task Add(Project project);
    System.Threading.Tasks.Task<List<Project>> GetAll();
}