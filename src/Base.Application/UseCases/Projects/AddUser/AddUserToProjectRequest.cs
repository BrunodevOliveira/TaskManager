namespace Base.Application.UseCases.Projects.AddUser;

public record AddUserToProjectRequest(Guid ProjectId, Guid UserId);