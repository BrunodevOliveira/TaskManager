using Base.Domain.Entities;
using Base.Domain.Repositories.Project;
using Microsoft.EntityFrameworkCore;
using Task = System.Threading.Tasks.Task;

namespace Base.Infrastructure.DataAccess.Repositories;

public class ProjectRepository : IProjectRepository
{
    private readonly BaseDbContext _context;
    
    public ProjectRepository(BaseDbContext context)
    {
        _context = context;
    }
    
    public async Task Add(Project project)
    {
         await _context.Projects.AddAsync(project);
    }

    public async Task<List<Project>> GetAll()
    {
        return await _context.Projects.AsNoTracking().ToListAsync();
    }

    public async Task<Project?> GetForId(Guid projectId)
    {
        // return await _context.Projects.FindAsync(projectId);
        return await _context.Projects
            .AsNoTracking()
            .Include(p => p.Tasks)
            .Include(p => p.ProjectUsers)
            .ThenInclude(pu => pu.User) //usado para especificar dados relacionados que estão um nível mais fundo na hierarquia. Ele sempre deve ser usado depois de um Include, pois ele continua a partir da entidade que o Include acabou de carregar
            .FirstOrDefaultAsync(p => p.Id == projectId);
    }
    

    public Task Update(Project project)
    {
        _context.Projects.Update(project);
        return Task.CompletedTask; 
    }

    public Task Delete(Guid projectId)
    {
        var projectToDelete = new Project { Id = projectId };
        _context.Projects.Remove(projectToDelete);
        return Task.CompletedTask;
    }

    public async Task<ProjectUser?> GetProjectUser(Guid projectId, Guid userId)
    {
        // Busca a entidade específica no banco de dados
        return await _context.ProjectUsers
            .FirstOrDefaultAsync(pu => pu.ProjectId == projectId && pu.UserId == userId);
    }
    public Task AddUserToProject(Guid projectId, Guid userId)
    {
       var projectUser = new ProjectUser { UserId = userId, ProjectId = projectId };
       _context.ProjectUsers.Add(projectUser);
        return Task.CompletedTask;
    }

    public void RemoveUserFromProject(ProjectUser projectUser)
    {
        // Apenas marca a entidade como modificada. O UnitOfWork fará o resto.
        _context.ProjectUsers.Update(projectUser);
    }
    
    public async Task<bool> DoesProjectExist(Guid projectId)
    {
        return await _context.Projects.AnyAsync(p => p.Id == projectId); 
    }

    public async Task<bool> IsUserInProject(Guid projectId, Guid userId)
    {
        return await _context.ProjectUsers.AnyAsync(p => p.UserId == userId && p.ProjectId == projectId);
    }

    public async Task<bool> IsUserMemberOfProject(Guid projectId, Guid userId)
    {
        return await _context.ProjectUsers.AnyAsync(p => p.UserId == userId && p.ProjectId == projectId);
    }
}