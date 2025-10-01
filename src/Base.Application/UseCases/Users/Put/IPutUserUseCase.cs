using Base.Communication.Requests;
using Base.Communication.Response;

namespace Base.Application.UseCases.Users.Put;

public interface IPutUserUseCase
{
    Task<ResponseUserJson> Execute(Guid id, RequestUserJson user);
}