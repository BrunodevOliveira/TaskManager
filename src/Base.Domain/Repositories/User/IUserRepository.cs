namespace Base.Domain.Repositories.User;
using Entities;

public interface IUserRepository
{
    System.Threading.Tasks.Task Add(User user);
    System.Threading.Tasks.Task<List<User>> GetAll();
    System.Threading.Tasks.Task<User?> GetById(Guid id);
    System.Threading.Tasks.Task Put(User user);
    System.Threading.Tasks.Task Delete(Guid id);
    System.Threading.Tasks.Task<bool> DoesEmailExist(string email);
    System.Threading.Tasks.Task<bool> DoesUserExist(Guid id);
    
}