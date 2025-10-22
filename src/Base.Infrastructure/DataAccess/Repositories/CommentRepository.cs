using Base.Domain.Entities;
using Base.Domain.Repositories.Comment;
using Microsoft.EntityFrameworkCore;
using Task = System.Threading.Tasks.Task;

namespace Base.Infrastructure.DataAccess.Repositories;

public class CommentRepository : ICommentRepository
{
    private readonly BaseDbContext _context;
    public CommentRepository(BaseDbContext context)
    {
        _context = context;
    }
    
    public async Task Add(Comment comment)
    {
        await _context.Comments.AddAsync(comment);
    }

    public async Task<List<Comment>> GetAllForTask(Guid taskId)
    {
        return await _context.Comments.AsNoTracking().Where(c => c.TaskId == taskId).ToListAsync(); 
    }

    public async Task<List<Comment>> GetAllForUser(Guid userId)
    {
        return await _context.Comments.AsNoTracking().Where(c => c.UserId == userId).ToListAsync();
    }

    public async Task<List<Comment>> GetAllForProject(Guid projectId)
    {
        return await _context.Comments.AsNoTracking().Where(c => c.Task.ProjectId == projectId).ToListAsync();
    }
    public async Task<Comment?> GetById(Guid commentId)
    {
        return await _context.Comments.AsNoTracking().FirstOrDefaultAsync(c => c.Id == commentId);
    }

    public Task Update(Comment comment)
    {
         _context.Comments.Update(comment);
         return Task.CompletedTask; 
    }

    public Task Delete(Guid commentId)
    {
        var commentDelete = new Comment {Id = commentId};
       _context.Comments.Remove(commentDelete);
       return Task.CompletedTask;
    }
}