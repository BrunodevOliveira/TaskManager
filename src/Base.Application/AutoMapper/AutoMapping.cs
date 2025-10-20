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
        CreateMap<RequestTaskJson, Domain.Entities.Task>()
            // Para cada propriedade string, só mapeie se a string de origem não for nula ou vazia
            .ForMember(dest => dest.Title, opt => opt.Condition(src => !string.IsNullOrWhiteSpace(src.Title)))
            .ForMember(dest => dest.Description,
                opt => opt.Condition(src => !string.IsNullOrWhiteSpace(src.Description)))
            // Para propriedades nullable como DateTime?, só mapeie se tiver um valor
            .ForMember(dest => dest.DueDate, opt => opt.Condition(src => src.DueDate.HasValue));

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
        CreateMap<Domain.Entities.Task, ResponseShortTaskJson>();
        CreateMap<Domain.Entities.Task, ResponseTaskJson>();
        CreateMap<Comment, RequestAddCommentJson>();
    }
} 