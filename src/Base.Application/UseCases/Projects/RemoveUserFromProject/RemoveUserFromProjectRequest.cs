namespace Base.Application.UseCases.Projects.RemoveUserOfProject;

public record RemoveUserFromProjectRequest(Guid ProjectId, Guid UserId);