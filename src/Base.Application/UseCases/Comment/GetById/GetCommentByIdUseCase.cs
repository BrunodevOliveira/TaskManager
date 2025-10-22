using AutoMapper;
using Base.Communication.Responses;
using Base.Domain.Repositories.Comment;
using Base.Exception;
using Base.Exception.ExceptionBase;

namespace Base.Application.UseCases.Comment.GetById;

public class GetCommentByIdUseCase : IGetCommentByIdUseCase
{
    private readonly ICommentRepository _commentRepository;
    private readonly IMapper _mapper;

    public GetCommentByIdUseCase(ICommentRepository commentRepository, IMapper mapper)
    {
        _commentRepository = commentRepository;
        _mapper = mapper;
    }

    public async Task<ResponseCommentJson> Execute(Guid commentId)
    {
        if (commentId == Guid.Empty) throw new ErrorOnValidationException([ResourceErrorMessages.COMMENT_ID_REQUIRED]);
        var commentEntity = await _commentRepository.GetById(commentId);

        if (commentEntity is null) throw new NotFoundException(ResourceErrorMessages.COMMENT_NOT_FOUND);
        
        return _mapper.Map<ResponseCommentJson>(commentEntity);
    }
}