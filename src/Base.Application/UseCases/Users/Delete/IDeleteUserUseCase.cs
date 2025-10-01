using Base.Communication.Requests;

namespace Base.Application.UseCases.Users.Delete;

public interface IDeleteUserUseCase
{
    Task Execute(Guid id);
}