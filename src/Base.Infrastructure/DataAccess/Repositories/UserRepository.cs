using Base.Domain.Entities;
using Base.Domain.Repositories.User;
using Microsoft.EntityFrameworkCore;
using Task = System.Threading.Tasks.Task;

namespace Base.Infrastructure.DataAccess.Repositories;

public class UserRepository : IUserRepository
{
    private readonly BaseDbContext _context;
    public UserRepository(BaseDbContext context)
    {
        _context = context;
    }
    public async Task Add(User user)
    {
        // Apenas informa ao EF para rastrear a nova entidade.
        // A operação de salvar ocorrerá no UnitOfWork.
        await _context.Users.AddAsync(user);
    }

    public async Task<List<User>> GetAll()
    {
       return await _context.Users.AsNoTracking().ToListAsync();
    }
    
    public async Task<User?> GetById(Guid id)
    {
        return await _context.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    }

    public Task Put(User user)
    {
         _context.Users.Update(user);
         return Task.CompletedTask; 
    }

    public Task Delete(Guid id)
    {
        var userToDelete = new User { Id = id };
        _context.Users.Remove(userToDelete);
        return Task.CompletedTask;
    }
    
    public async Task<bool> DoesEmailExist(string email)
    {
        return await _context.Users.AnyAsync(u => u.Email == email);
    }

    public async Task<bool> DoesUserExist(Guid userId)
    {
        return await _context.Users.AnyAsync(u => u.Id == userId);
    }
}