using Base.Communication.Responses;

namespace Base.Application.UseCases.Comment.GetAllCommentsForUse;

public interface IGetAllCommentsForUserUseCase
{
    Task<ResponseAllCommentsForUserJson> Execute(Guid userId);
}