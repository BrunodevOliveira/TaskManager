using AutoMapper;
using Base.Communication.Responses;
using Base.Domain.Repositories.Comment;
using Base.Domain.Repositories.Project;
using Base.Exception;
using Base.Exception.ExceptionBase;

namespace Base.Application.UseCases.Comment.GetAllCommentsForProject;

public class GetAllCommentsForProjectUseCase : IGetAllCommentsForProject
{
    private  readonly ICommentRepository  _commentRepository;
    private readonly IProjectRepository _projectRepository;
    private readonly IMapper _mapper;

    public GetAllCommentsForProjectUseCase(ICommentRepository commentRepository, IProjectRepository projectRepository, IMapper mapper)
    {
        _commentRepository = commentRepository;
        _projectRepository = projectRepository;
        _mapper = mapper;
    }

    public async Task<ResponseAllCommentsForProjectJson> Execute(Guid projectId)
    {
        if (projectId == Guid.Empty) throw new ErrorOnValidationException([ResourceErrorMessages.PROJECT_ID_REQUIRED]);
        
        var projectExist = await _projectRepository.DoesProjectExist(projectId);
        if (!projectExist) throw new NotFoundException(ResourceErrorMessages.PROJECT_NOT_FOUND);
        
        var commentsEntity = await _commentRepository.GetAllForProject(projectId);
        var commentsResponse = _mapper.Map<List<ResponseCommentJson>>(commentsEntity);

        return new ResponseAllCommentsForProjectJson
        {
            Comments = commentsResponse
        };
    }
}