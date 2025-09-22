using Base.Application.Security.Cryptography;
using Base.Domain.Repositories;
using Base.Domain.Repositories.Comment;
using Base.Domain.Repositories.Project;
using Base.Domain.Repositories.Task;
using Base.Domain.Repositories.User;
using Base.Infrastructure.DataAccess;
using Base.Infrastructure.DataAccess.Repositories;
using Base.Infrastructure.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Base.Infrastructure;

public static class DependencyInjectionExtension
{
    public static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        AddDbContext(services, configuration);
        AddRepositories(services);
        AddSecurity(services);
    }
    
    private static void AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IProjectRepository, ProjectRepository>();
        services.AddScoped<ITaskRepository, TaskRepository>();
        services.AddScoped<ICommentRepository, CommentRepository>();
    }

    private static void AddSecurity(IServiceCollection services)
    {
        services.AddScoped<IPasswordEncrypter, BCryptPasswordEncrypter>();
    }

    private static void AddDbContext(IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Connection");
        
        var version = new Version(8,0,37);//A versão passada como parâmetro deve ser a do Banco de dados
        
        var serverVersion = new MySqlServerVersion(version);
        
        services.AddDbContext<BaseDbContext>(config => config.UseMySql(connectionString, serverVersion));
    }
}