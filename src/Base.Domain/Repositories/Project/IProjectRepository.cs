namespace Base.Domain.Repositories.Project;
using Entities;

public interface IProjectRepository
{
    System.Threading.Tasks.Task Add(Project project);
    System.Threading.Tasks.Task<List<Project>> GetAll();
    System.Threading.Tasks.Task<Project?> GetForId(Guid projectId) ;
    System.Threading.Tasks.Task Update(Project project) ;
    System.Threading.Tasks.Task Delete(Guid projectId) ;
    System.Threading.Tasks.Task AddUserToProject(Guid projectId, Guid userId);
    System.Threading.Tasks.Task <ProjectUser?> GetProjectUser(Guid projectId, Guid userId);
    void RemoveUserFromProject(ProjectUser projectUser);
    System.Threading.Tasks.Task<bool> DoesProjectExist(Guid projectId);
    System.Threading.Tasks.Task<bool> IsUserInProject(Guid projectId, Guid userId);
    
    Task<bool> IsUserMemberOfProject(Guid projectId, Guid userId);
}
