using AutoMapper;
using Base.Communication.Requests;
using Base.Communication.Response;
using Base.Domain.Entities;


namespace Base.Application.AutoMapper;

public class AutoMapping : Profile
{
    public AutoMapping()
    {
        RequestToEntity();
        EntityToResponse();
    }
    private void RequestToEntity()
    {
        CreateMap<RequestRegisterUserJson, User>();
        CreateMap<RequestUserJson, User>(); 
        CreateMap<RequestCreateProjectJson, Project>();
        CreateMap<RequestAddTaskJson, Domain.Entities.Task>();
        CreateMap<RequestAddCommentJson, Comment>();
      
    }

    private void EntityToResponse()
    {
        CreateMap<User, ResponseRegisterUserJson>();
        CreateMap<User, ResponseUserJson>(); 
        CreateMap<Project, ResponseProjectJson>();
        CreateMap<Domain.Entities.Task, RequestAddTaskJson>();
        CreateMap<Comment, RequestAddCommentJson>();
    }
} 