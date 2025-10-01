using Base.Application.UseCases.Comment.Add;
using Base.Application.UseCases.Comment.GetAll;
using Base.Communication.Requests;
using Base.Communication.Response;
using Microsoft.AspNetCore.Mvc;

namespace Base.API.Controllers.Comment;

[Route("api/[controller]")]
[ApiController]
public class CommentController : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(ResponseCommentJson), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ResponseErrorJson),StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> AddComment([FromBody] RequestAddCommentJson  request, [FromServices] ICommentAddUseCase useCase)
    {
        var result = await useCase.Execute(request);
        return Ok(result);
    }

    [HttpGet("{id}")]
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
}
