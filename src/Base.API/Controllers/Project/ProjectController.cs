using Base.Application.UseCases.Projects.Create;
using Base.Application.UseCases.Projects.GetAll;
using Base.Communication.Requests;
using Base.Communication.Response;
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
        [FromBody] RequestCreateProjectJson request,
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
    
}