namespace Base.Domain.Repositories.Comment;
using Entities;

public interface ICommentRepository
{
    System.Threading.Tasks.Task Add(Comment comment);
    System.Threading.Tasks.Task<List<Comment>> GetAllForTask(Guid taskId);
}