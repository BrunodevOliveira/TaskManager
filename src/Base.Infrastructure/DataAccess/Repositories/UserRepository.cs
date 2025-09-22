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

    public async Task<bool> DoesEmailExist(string email)
    {
        return await _context.Users.AnyAsync(u => u.Email == email);
    }
}