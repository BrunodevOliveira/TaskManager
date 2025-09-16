using Base.Communication.Response;

namespace Base.Application.UseCases.Users.GetAll;

public interface IGetAllUsersUseCase
{
    System.Threading.Tasks.Task<ResponseAllUsersJson> Execute();
}