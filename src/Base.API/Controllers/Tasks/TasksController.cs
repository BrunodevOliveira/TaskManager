using Base.Application.UseCases.Tasks.Add;
using Base.Application.UseCases.Tasks.GetAll;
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
    [ProducesResponseType(typeof(ResponseTaskJson), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ResponseErrorJson),StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> AddTask([FromServices] IAddTaskUseCase useCase, [FromBody] RequestAddTaskJson request)
    {
        var response = await useCase.Execute(request);
        return Created("",  response);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ResponseAllTaskForProjectJson), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> GetAllForProject([FromRoute] Guid id, [FromServices] IGetAllTasksForProjectUseCase  useCase)
    {
        var response = await useCase.Execute(id);
        if(response.Tasks.Count == 0)
        {
            return NoContent();
        }
        return Ok(response.Tasks);
    }
}