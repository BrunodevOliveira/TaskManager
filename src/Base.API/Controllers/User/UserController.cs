using Base.Application.UseCases.Comment.GetAllCommentsForUse;
using Base.Application.UseCases.Users.Delete;
using Base.Application.UseCases.Users.GetAll;
using Base.Application.UseCases.Users.GetForId;
using Base.Application.UseCases.Users.Put;
using Base.Application.UseCases.Users.Register;
using Base.Communication.Requests;
using Base.Communication.Response;
using Base.Communication.Responses;
using Microsoft.AspNetCore.Mvc;

namespace Base.API.Controllers.User;

[Route("api/[controller]")]
[ApiController]
public class UserController : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(ResponseRegisterUserJson),StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ResponseErrorJson),StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register(
        [FromBody] RequestRegisterUserJson request, [FromServices] IRegisterUserUseCase useCase
    )
    {
        var response = await useCase.Execute(request);
        return Created(string.Empty, response);
    }

    [HttpGet] 
    [ProducesResponseType(typeof(ResponseAllUsersJson),StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> GetAll([FromServices] IGetAllUsersUseCase useCase )
    {
        var response = await useCase.Execute();
        if (response.Users.Count == 0) return NoContent();
        
        return Ok(response);
    }

    [HttpGet("{userId}/comments")]
    [ProducesResponseType(typeof(ResponseAllCommentsForUserJson), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ResponseErrorJson),StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetAllCommentsForUser([FromRoute] Guid userId, [FromServices] IGetAllCommentsForUserUseCase useCase)
    {
        var response = await useCase.Execute(userId);
        if(response.Comments.Count == 0) return NoContent();
        
        return Ok(response);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ResponseUserJson),StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseErrorJson),StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseErrorJson),StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetUser([FromServices] IGetUserForIdUseCase useCase, [FromRoute] Guid id)
    {
        var response = await useCase.Execute(id);
        
        return Ok(response);
    }

    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ResponseUserJson), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateUser([FromServices] IPutUserUseCase useCase, [FromRoute] Guid id,
        [FromBody] RequestUserJson user)
    {
        var response = await useCase.Execute(id, user);
        return Ok(response);
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteUser([FromServices] IDeleteUserUseCase useCase, [FromRoute] Guid id)
    {
         await useCase.Execute(id);
         return NoContent();
    }
}
