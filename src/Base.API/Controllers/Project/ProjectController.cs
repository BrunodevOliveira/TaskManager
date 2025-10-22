using Base.Application.UseCases.Comment.GetAllCommentsForProject;
using Base.Application.UseCases.Projects.AddUser;
using Base.Application.UseCases.Projects.Create;
using Base.Application.UseCases.Projects.Delete;
using Base.Application.UseCases.Projects.GetAll;
using Base.Application.UseCases.Projects.GetForId;
using Base.Application.UseCases.Projects.RemoveUserOfProject;
using Base.Application.UseCases.Projects.Update;
using Base.Application.UseCases.Tasks.GetAll;
using Base.Communication.Requests;
using Base.Communication.Response;
using Base.Communication.Responses;
using Microsoft.AspNetCore.Mvc;

namespace Base.API.Controllers.Project;

[Route("api/[controller]")]
[ApiController]
public class ProjectController : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(ResponseProjectJson),StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ResponseErrorJson),StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register(
        [FromBody] RequestProjectJson request,
        [FromServices] ICreateProjectUseCase useCase
    )
    {
        var response = await useCase.Execute(request);
        return Created("", response);
    }

    [HttpGet]
    [ProducesResponseType(typeof(ReponseAllProjectsJson),StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseErrorJson),StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetAll([FromServices] IGetAllProjectsUseCase useCase)
    {
        var response = await useCase.Execute();
        if(response.Projects.Count == 0) return NoContent();  
        
        return Ok(response);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ResponseProjectJson), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetProjectForId([FromRoute] Guid id,
        [FromServices] IGetProjectForIdUseCase useCase)
    {
        var response = await useCase.Execute(id);
        return Ok(response);
    }
    
    [HttpGet("{projectId}/tasks")]
    [ProducesResponseType(typeof(ResponseAllTaskForProjectJson), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> GetAllTasksForProject([FromRoute] Guid projectId, [FromServices] IGetAllTasksForProjectUseCase  useCase)
    {
        var response = await useCase.Execute(projectId);
        if(response.Tasks.Count == 0)
        {
            return NoContent();
        }
        return Ok(response.Tasks);
    }
    
    [HttpGet("{projectId}/comments")]
    [ProducesResponseType(typeof(ResponseAllCommentsForUserJson), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ResponseErrorJson),StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetAllCommentsForProject([FromRoute] Guid projectId, [FromServices] IGetAllCommentsForProject useCase)
    {
        var response = await useCase.Execute(projectId);
        if(response.Comments.Count == 0) return NoContent();
        
        return Ok(response);
    }

    [HttpPost("{projectId}/users/{userId}")]
    [ProducesResponseType(typeof(ResponseProjectJson),StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseErrorJson),StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AddUserToProject([FromServices] IAddUserToProjectUseCase useCase,
        [FromRoute] Guid projectId, [FromRoute] Guid userId)
    {
         await useCase.Execute(projectId, userId);
         return NoContent();
         
    }
    
    [HttpDelete("{projectId}/users/{userId}")]
    [ProducesResponseType(typeof(ResponseProjectJson),StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseErrorJson),StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoveUserFromProject([FromServices] IRemoveUserFromProjectUseCase useCase,
        [FromRoute] Guid projectId, [FromRoute] Guid userId)
    {
        await useCase.Execute(projectId, userId);
        return NoContent();
         
    }

    [HttpPost("{id}")]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateProject([FromRoute] Guid id, [FromBody] RequestProjectJson request,
        [FromServices] IUpdateProjectUseCase useCase)
    {
        var response = await useCase.Execute(id, request);
        return Ok(response);
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteProject([FromRoute] Guid id, [FromServices] IDeleteProjectUseCase useCase)
    {
        await useCase.Execute(id);
        return NoContent();
    }
    
    
}