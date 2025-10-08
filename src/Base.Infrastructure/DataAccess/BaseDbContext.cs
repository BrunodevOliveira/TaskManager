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
 
    public DbSet<ProjectUser> ProjectUsers { get; set; }
    
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        //define regras específicas para entidade ProjectUser
        modelBuilder.Entity<ProjectUser>(entity =>
        {
            // Define a chave primária composta (ProjectId, UserId) para que o mesmo usuário não possa ser adicionado duas vezes ao mesmo projeto
            entity.HasKey(e => new { e.ProjectId, e.UserId });

            // Configura o relacionamento com Project - Cada projeto poderá ter vários usuários
            entity.HasOne(e => e.Project)
                .WithMany(p => p.ProjectUsers)
                .HasForeignKey(e => e.ProjectId);

            // Configura o relacionamento com User - Cada usuário poderá estar em vários projetos
            entity.HasOne(e => e.User)
                .WithMany(u => u.ProjectUsers)
                .HasForeignKey(e => e.UserId);
        });
    }
}