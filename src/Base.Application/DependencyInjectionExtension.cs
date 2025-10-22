using Base.Application.AutoMapper;
using Base.Application.UseCases.Comment.Add;
using Base.Application.UseCases.Comment.Delete;
using Base.Application.UseCases.Comment.GetAll;
using Base.Application.UseCases.Comment.GetAllCommentsForProject;
using Base.Application.UseCases.Comment.GetAllCommentsForUse;
using Base.Application.UseCases.Comment.GetById;
using Base.Application.UseCases.Comment.Update;
using Base.Application.UseCases.Projects.AddUser;
using Base.Application.UseCases.Projects.Create;
using Base.Application.UseCases.Projects.Delete;
using Base.Application.UseCases.Projects.GetAll;
using Base.Application.UseCases.Projects.GetForId;
using Base.Application.UseCases.Projects.RemoveUserFromProject;
using Base.Application.UseCases.Projects.RemoveUserOfProject;
using Base.Application.UseCases.Projects.Update;
using Base.Application.UseCases.Tasks.Add;
using Base.Application.UseCases.Tasks.AssignUserToTask;
using Base.Application.UseCases.Tasks.ChangeTaskStatus;
using Base.Application.UseCases.Tasks.Delete;
using Base.Application.UseCases.Tasks.GetAll;
using Base.Application.UseCases.Tasks.GetForId;
using Base.Application.UseCases.Tasks.Update;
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
        // UseCases de User 
        services.AddScoped<IRegisterUserUseCase, RegisterUserUseCase>();
        services.AddScoped<IGetAllUsersUseCase, GetAllUsersUseCaseUseCase>();
        services.AddScoped<IGetUserForIdUseCase, GetUserForIdUseCase>();
        services.AddScoped<IDeleteUserUseCase, DeleteUserUseCase>();
    
        // UseCases de Project
        services.AddScoped<ICreateProjectUseCase, CreateProjectUseCase>();
        services.AddScoped<IGetAllProjectsUseCase, GetAllProjectsUseCase>();
        services.AddScoped<IGetProjectForIdUseCase, GetProjectForIdUseCase>(); 
        services.AddScoped<IUpdateProjectUseCase, UpdateProjectUseCase>();        
        services.AddScoped<IDeleteProjectUseCase, DeleteProjectUseCase>();         
        services.AddScoped<IAddUserToProjectUseCase, AddUserToProjectUseCase>();   
        services.AddScoped<IRemoveUserFromProjectUseCase, RemoveUserFromProjectUseCase>();   
   
        // UseCases de Task
        services.AddScoped<IAddTaskUseCase, AddTaskUseCase>();
        services.AddScoped<IGetAllTasksForProjectUseCase, GetAllTasksForProjectUseCase>();
        services.AddScoped<IGetTaskForIdUseCase, GetTaskForIdUseCase>();   
        services.AddScoped<IUpdateTaskUseCase, UpdateTaskUseCase>();
        services.AddScoped<IDeleteTaskUseCase, DeleteTaskUseCase>();
        services.AddScoped<IAssignUserToTaskUseCase, AssignUserToTaskUseCase>();
        services.AddScoped<IChangeTaskStatusUseCase, ChangeTaskStatusUseCase>();
   
        // UseCases de Comment 
        services.AddScoped<ICommentAddUseCase, CommentAddUseCase>();
        services.AddScoped<IGetAllCommentsForTaskUseCase, GetAllCommentsForTaskUseCaseUseCase>();
        services.AddScoped<IUpdateCommentUseCase, UpdateCommentUseCase>();
        services.AddScoped<IDeleteCommentUseCase, DeleteCommentUseCase>();
        services.AddScoped<IGetCommentByIdUseCase, GetCommentByIdUseCase>();
        services.AddScoped<IGetAllCommentsForUserUseCase, GetAllCommentsForUserUseCase>();
        services.AddScoped<IGetAllCommentsForProject, GetAllCommentsForProjectUseCase>();
        
    }
}