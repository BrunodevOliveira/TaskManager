using Base.Domain.Repositories;

namespace Base.Infrastructure.DataAccess;

public class UnitOfWork : IUnitOfWork
{
    private readonly BaseDbContext _context;
    public UnitOfWork(BaseDbContext context)
    {
        _context = context;
    }
    public async Task Commit() => await _context.SaveChangesAsync();
}