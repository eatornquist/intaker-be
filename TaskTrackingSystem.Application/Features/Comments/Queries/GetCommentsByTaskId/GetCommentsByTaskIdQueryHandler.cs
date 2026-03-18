using MediatR;
using TaskTrackingSystem.Application.Common.Exceptions;
using TaskTrackingSystem.Application.Features.Comments.DTOs;
using TaskTrackingSystem.Domain.Repositories;

namespace TaskTrackingSystem.Application.Features.Comments.Queries.GetCommentsByTaskId;

public class GetCommentsByTaskIdQueryHandler : IRequestHandler<GetCommentsByTaskIdQuery, IReadOnlyList<CommentDto>>
{
    private readonly ICommentRepository _commentRepository;
    private readonly ISprintTaskRepository _taskRepository;

    public GetCommentsByTaskIdQueryHandler(
        ICommentRepository commentRepository,
        ISprintTaskRepository taskRepository)
    {
        _commentRepository = commentRepository;
        _taskRepository = taskRepository;
    }

    public async Task<IReadOnlyList<CommentDto>> Handle(GetCommentsByTaskIdQuery request, CancellationToken cancellationToken)
    {
        var task = await _taskRepository.GetByIdAsync(request.TaskId, cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Entities.SprintTask), request.TaskId);

        var comments = await _commentRepository.GetByTaskIdAsync(task.Id, cancellationToken);

        return comments
            .Select(c => new CommentDto(
                c.Id,
                c.TaskId,
                c.ParentCommentId,
                c.AuthorId,
                $"{c.Author.FirstName} {c.Author.LastName}",
                c.Content,
                c.CreatedAtUtc,
                c.UpdatedAtUtc))
            .ToList();
    }
}
