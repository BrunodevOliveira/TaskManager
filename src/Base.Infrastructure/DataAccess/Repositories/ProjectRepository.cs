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

    public async Task<bool> DoesProjectExist(Guid projectId)
    {
        return await _context.Projects.AnyAsync(p => p.Id == projectId); 
    }
    
}