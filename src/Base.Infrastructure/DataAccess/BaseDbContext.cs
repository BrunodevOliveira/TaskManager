using Base.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Task = Base.Domain.Entities.Task;

namespace Base.Infrastructure.DataAccess;

public class BaseDbContext : DbContext
{
    public BaseDbContext(DbContextOptions<BaseDbContext> options) : base(options){ }
    
    public DbSet<User> Users { get; set; }
    public DbSet<Project> Projects { get; set; }
    public DbSet<Task> Tasks { get; set; }
    public DbSet<Comment> Comments { get; set; }
    
}