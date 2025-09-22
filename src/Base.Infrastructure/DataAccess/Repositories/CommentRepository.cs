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
}