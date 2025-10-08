using AutoMapper;
using Base.Communication.Requests;
using Base.Communication.Response;
using Base.Communication.Responses;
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
        CreateMap<RequestProjectJson, Project>();
        CreateMap<RequestAddTaskJson, Domain.Entities.Task>();
        CreateMap<RequestAddCommentJson, Comment>();
      
    }

    private void EntityToResponse()
    {
        CreateMap<User, ResponseRegisterUserJson>();
        CreateMap<User, ResponseUserJson>(); 
        CreateMap<Project, ResponseShortProjectJson>();
        CreateMap<Project, ResponseProjectJson>()
            .ForMember(dest => dest.Users,  //ForMember: Define qual propriedade de DESTINO (ResponseProjectJson) será configurada
                opt => opt.MapFrom(src => src.ProjectUsers.Select(pu => pu.User))); //MapFrom: Define DE ONDE e COMO extrair os dados da origem para preencher essa propriedade.
                //MapFrom: Para obter os usuários, precisamos navegar pela coleção ProjectUsers e selecionar apenas a propriedade User de cada item.
        CreateMap<Domain.Entities.Task, ResponseTaskJson>();
        CreateMap<Comment, RequestAddCommentJson>();
    }
} 