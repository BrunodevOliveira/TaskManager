namespace Base.Domain.Repositories.User;
using Entities;

public interface IUserRepository
{
    System.Threading.Tasks.Task Add(User user);
    System.Threading.Tasks.Task<List<User>> GetAll();
    System.Threading.Tasks.Task<bool> DoesEmailExist(string email);
    
}