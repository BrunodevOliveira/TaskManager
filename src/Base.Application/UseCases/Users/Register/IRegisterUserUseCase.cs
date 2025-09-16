using Base.Communication.Requests;
using Base.Communication.Response;

namespace Base.Application.UseCases.Users.Register;

public interface IRegisterUserUseCase
{
    System.Threading.Tasks.Task<ResponseRegisterUserJson> Execute(RequestRegisterUserJson request);
}