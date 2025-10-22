using AutoMapper;
using Base.Communication.Responses;
using Base.Domain.Repositories.Comment;
using Base.Domain.Repositories.User;
using Base.Exception;
using Base.Exception.ExceptionBase;

namespace Base.Application.UseCases.Comment.GetAllCommentsForUse;

public class GetAllCommentsForUserUseCase : IGetAllCommentsForUserUseCase
{
    private  readonly ICommentRepository _commentRepository;
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;

    public GetAllCommentsForUserUseCase(ICommentRepository commentRepository, IMapper mapper, IUserRepository userRepository)
    {
        _commentRepository = commentRepository;
        _mapper = mapper;
        _userRepository = userRepository;
    }

    public async Task<ResponseAllCommentsForUserJson> Execute(Guid userId)
    {
        if (userId == Guid.Empty) throw new ErrorOnValidationException([ResourceErrorMessages.USER_ID_REQUIRED]);
        
        var userExists = await _userRepository.DoesUserExist(userId);
        if (!userExists) throw new NotFoundException(ResourceErrorMessages.USER_NOT_FOUND);
            
        var commentsByUserEntity = await _commentRepository.GetAllForUser(userId);
        
        // Mapeie a LISTA de entidades para uma LISTA de DTOs
        var commentsResponse = _mapper.Map<List<ResponseCommentJson>>(commentsByUserEntity);

        return new ResponseAllCommentsForUserJson
        {
            Comments = commentsResponse
        };
    }
}