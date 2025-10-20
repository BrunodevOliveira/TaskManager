using Base.Domain.Repositories.Task;
using Microsoft.EntityFrameworkCore;

namespace Base.Infrastructure.DataAccess.Repositories;

public class TaskRepository : ITaskRepository
{
    private readonly BaseDbContext _context;
    public TaskRepository(BaseDbContext context)
    {
        _context = context;
    }
    
    public async Task Add(Domain.Entities.Task task)
    {
        await _context.Tasks.AddAsync(task);
    }

    public async Task<List<Domain.Entities.Task>> GetAllForProject(Guid projectId)
    {
        return await _context.Tasks.AsNoTracking().Where(t => t.ProjectId == projectId).ToListAsync();
    }

    public async Task<Domain.Entities.Task?> GetTaskForId(Guid taskId)
    {
        return await _context.Tasks.AsNoTracking().FirstOrDefaultAsync(t => t.Id == taskId);
    }

    public async Task<bool> DoesTaskExist(Guid taskId)
    {
        return await _context.Tasks.AnyAsync(t => t.Id == taskId);
    }

    public Task Update(Domain.Entities.Task task)
    {
        _context.Tasks.Update(task);
        return Task.CompletedTask; 
    }

    public Task Delete(Guid taskId)
    {
        var taskDelete = new Domain.Entities.Task { Id = taskId };
        _context.Tasks.Remove(taskDelete);
        return Task.CompletedTask;
    }
    
}