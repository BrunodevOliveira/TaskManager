using Base.Application.UseCases.Comment.Add;
using Base.Application.UseCases.Comment.Delete;
using Base.Application.UseCases.Comment.GetAll;
using Base.Application.UseCases.Comment.GetById;
using Base.Application.UseCases.Comment.Update;
using Base.Communication.Requests;
using Base.Communication.Response;
using Base.Communication.Responses;
using Microsoft.AspNetCore.Mvc;

namespace Base.API.Controllers.Comment;

[Route("api/[controller]")]
[ApiController]
public class CommentController : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(ResponseCommentJson), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> AddComment([FromBody] RequestAddCommentJson request,
        [FromServices] ICommentAddUseCase useCase)
    {
        var result = await useCase.Execute(request);
        return Created(string.Empty, result);
    }

    [HttpGet("{commentId}")]
    [ProducesResponseType(typeof(ResponseCommentJson), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetById([FromRoute] Guid commentId, [FromServices] IGetCommentByIdUseCase useCase)
    {
        var result = await useCase.Execute(commentId);
        return Ok(result);
    }
    
    
    // TODO: UserId deve vir de um token JWT no futuro e ser retirado da rota
    [HttpPut("{userId}/comment/{commentId}")]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status204NoContent)] 
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update([FromRoute] Guid userId, [FromRoute] Guid commentId,
        [FromBody] RequestUpdateCommentJson request, [FromServices] IUpdateCommentUseCase useCase)
    {
        await useCase.Execute(userId, commentId, request);
        return NoContent();
    }

    [HttpDelete("{userId}/comment/{commentId}")]
    [ProducesResponseType(typeof(ResponseCommentJson), StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Delete([FromRoute] Guid userId, [FromRoute] Guid commentId,
        [FromServices] IDeleteCommentUseCase useCase)
    {
        await useCase.Execute(userId, commentId);
        return NoContent();
    }
}