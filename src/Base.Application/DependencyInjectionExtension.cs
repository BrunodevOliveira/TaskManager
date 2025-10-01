using Base.Application.AutoMapper;
using Base.Application.UseCases.Comment.Add;
using Base.Application.UseCases.Comment.GetAll;
using Base.Application.UseCases.Projects.Create;
using Base.Application.UseCases.Projects.GetAll;
using Base.Application.UseCases.Tasks.Add;
using Base.Application.UseCases.Tasks.GetAll;
using Base.Application.UseCases.Users.Delete;
using Base.Application.UseCases.Users.GetAll;
using Base.Application.UseCases.Users.GetForId;
using Base.Application.UseCases.Users.Register;
using Microsoft.Extensions.DependencyInjection;

namespace Base.Application;

/*
 * Métodos de extensão nos permitem adicionar funcionalidades a tipos existentes sem precisar modificar o código original
    deles, tornando nosso próprio código mais fluente e organizado.
 * Regras para uma classe de extensão:
 *  1- A classe DEVE ser estática
 *  2- O método DEVe ser estático
 *  3- O 'this' antes do primeiro parâmetro o torna um método de extensão
 * Ao usar this IServiceCollection services, você está dizendo ao compilador: "Este método AddAplication agora é uma nova ferramenta que
     pertence a qualquer objeto do tipo IServiceCollection."
 */

public static class DependencyInjectionExtension
{
    public static void AddAplication(this IServiceCollection services)
    {
        AddAutoMapper(services);
        AddUseCase(services);
    }
    
    private static void AddAutoMapper(IServiceCollection services)
    {
        services.AddAutoMapper(typeof(AutoMapping));
    }

    private static void AddUseCase(IServiceCollection services)
    {
        services.AddScoped<IRegisterUserUseCase, RegisterUserUseCase>();
        services.AddScoped<IGetAllUsersUseCase, GetAllUsersUseCaseUseCase>();
        services.AddScoped<IGetUserForIdUseCase, GetUserForIdUseCase>();
        services.AddScoped<IDeleteUserUseCase, DeleteUserUseCase>();
        services.AddScoped<ICreateProjectUseCase, CreateProjectUseCase>();
        services.AddScoped<IGetAllProjectsUseCase, GetAllProjectsUseCase>();
        services.AddScoped<IAddTaskUseCase, AddTaskUseCase>();
        services.AddScoped<IGetAllTasksForProjectUseCase, GetAllTasksForProjectUseCase>();
        services.AddScoped<ICommentAddUseCase, CommentAddUseCase>();
        services.AddScoped<IGetAllCommentsForTaskUseCase, GetAllCommentsForTaskUseCaseUseCase>();
        
    }
}