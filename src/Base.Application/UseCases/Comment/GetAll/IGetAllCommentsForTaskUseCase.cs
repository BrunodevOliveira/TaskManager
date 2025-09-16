using Base.Communication.Requests;
using Base.Communication.Responses;

namespace Base.Application.UseCases.Comment.GetAll;

public interface IGetAllCommentsForTaskUseCase
{
    Task<ResponseAllCommentsForTaskJson> Execute(RequestAllCommentsForTaskJson request);
}