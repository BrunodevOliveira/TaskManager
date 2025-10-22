using Base.Communication.Responses;

namespace Base.Application.UseCases.Comment.GetAllCommentsForProject;

public interface IGetAllCommentsForProject
{
    Task<ResponseAllCommentsForProjectJson> Execute(Guid projectId);
}