using Base.Application.UseCases.Comment.GetAll;
using Base.Application.UseCases.Projects.Delete;
using Base.Application.UseCases.Tasks.Add;
using Base.Application.UseCases.Tasks.AssignUserToTask;
using Base.Application.UseCases.Tasks.ChangeTaskStatus;
using Base.Application.UseCases.Tasks.Delete;
using Base.Application.UseCases.Tasks.GetAll;
using Base.Application.UseCases.Tasks.GetForId;
using Base.Application.UseCases.Tasks.Update;
using Base.Communication.Requests;
using Base.Communication.Response;
using Base.Communication.Responses;
using Microsoft.AspNetCore.Mvc;

namespace Base.API.Controllers.Tasks;

[Route("api/[controller]")]
[ApiController]
public class TasksController : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(ResponseShortTaskJson), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ResponseErrorJson),StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> AddTask([FromServices] IAddTaskUseCase useCase, [FromBody] RequestAddTaskJson request)
    {
        var response = await useCase.Execute(request);
        return Created("",  response);
    }
    
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ResponseTaskJson), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetTaskForId([FromRoute] Guid id, [FromServices] IGetTaskForIdUseCase useCase)
    {
        var response = await useCase.Execute(id);
        return Ok(response);
    }
    
    
    [HttpGet("{taskId}/comments")]
    [ProducesResponseType(typeof(ResponseAllCommentsForTaskJson), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> GetAllCommentsForTask([FromRoute] Guid id,
        [FromServices] IGetAllCommentsForTaskUseCase useCase)
    {
        var result = await useCase.Execute(id);

        if (!result.Comments.Any())
        {
            return NoContent();
        }

        return Ok(result);
    }
    

    [HttpPost("{id}")]
    [ProducesResponseType(typeof(ResponseTaskJson), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateTask([FromRoute] Guid id, [FromBody] RequestTaskJson request,  [FromServices] IUpdateTaskUseCase useCase)
    {
        var response = await useCase.Execute(id, request);
        
        return Ok(response);
    }

    [HttpPatch()]
    [Route("{taskId:guid}/assign/{userId:guid}")]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AssignTask([FromRoute] Guid taskId,[FromRoute] Guid userId, [FromServices] IAssignUserToTaskUseCase useCase)
    {
        await useCase.Execute(taskId, userId);
        return NoContent();
    }

    [HttpPatch("change-status")]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ChangeTaskStatus([FromBody] RequestChangeTaskStatusJson request, [FromServices] IChangeTaskStatusUseCase useCase)
    {
        await useCase.Execute(request.TaskId, request.UserId, request.Status);
        return NoContent();
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteTask([FromRoute] Guid id,  [FromServices] IDeleteTaskUseCase useCase)
    {
        await useCase.Execute(id);
        return NoContent();
    }
}