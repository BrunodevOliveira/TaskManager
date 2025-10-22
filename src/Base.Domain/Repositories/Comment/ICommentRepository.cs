namespace Base.Domain.Repositories.Comment;
using Entities;

public interface ICommentRepository
{
    System.Threading.Tasks.Task Add(Comment comment);
    System.Threading.Tasks.Task<List<Comment>> GetAllForTask(Guid taskId);
    
    System.Threading.Tasks.Task<List<Comment>> GetAllForUser(Guid userId);
    System.Threading.Tasks.Task<List<Comment>> GetAllForProject(Guid projectId);
    
    System.Threading.Tasks.Task<Comment?> GetById(Guid commentId);
    System.Threading.Tasks.Task Update(Comment comment);
    System.Threading.Tasks.Task Delete(Guid commentId);
    
}