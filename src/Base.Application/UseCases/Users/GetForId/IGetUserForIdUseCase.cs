using Base.Communication.Response;

namespace Base.Application.UseCases.Users.GetForId;

public interface IGetUserForIdUseCase
{
  Task<ResponseUserJson> Execute(Guid id);   
}