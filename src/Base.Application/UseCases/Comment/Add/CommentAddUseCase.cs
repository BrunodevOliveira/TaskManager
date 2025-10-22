using AutoMapper;
using Base.Communication.Requests;
using Base.Communication.Response;
using Base.Communication.Responses;
using Base.Domain.Repositories;
using Base.Domain.Repositories.Comment;
using Base.Exception.ExceptionBase;

namespace Base.Application.UseCases.Comment.Add;

public class CommentAddUseCase : ICommentAddUseCase
{
    private readonly ICommentRepository _commentRepository;
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;

    public CommentAddUseCase(ICommentRepository commentRepository, IMapper mapper, IUnitOfWork unitOfWork)
    {
        _commentRepository = commentRepository;
        _mapper = mapper;
        _unitOfWork = unitOfWork;
    }
    
    public async Task<ResponseCommentJson> Execute(RequestAddCommentJson request)
    {
        var entity = _mapper.Map<Domain.Entities.Comment>(request);
        // entity.UserId = //Mock do idUsuário até criar JWT Token
        
        await _commentRepository.Add(entity);
        await _unitOfWork.Commit();
        
        return _mapper.Map<ResponseCommentJson>(entity);
    }

    private void ValidateFormat(RequestAddCommentJson request)
    {
        var validator = new CommentAddValidator();
        var result = validator.Validate(request);

        if (result.IsValid) return;
        
        var errorMessages = result.Errors.Select(e => e.ErrorMessage).ToList();
        
        throw new ErrorOnValidationException(errorMessages);
    }
}