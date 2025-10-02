using Base.Communication.Response;

namespace Base.Application.UseCases.Projects.GetForId;

public interface IGetProjectForIdUseCase
{
    Task<ResponseProjectJson> Execute(Guid id);
}