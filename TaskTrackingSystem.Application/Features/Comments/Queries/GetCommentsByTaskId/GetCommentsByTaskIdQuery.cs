using MediatR;
using TaskTrackingSystem.Application.Features.Comments.DTOs;

namespace TaskTrackingSystem.Application.Features.Comments.Queries.GetCommentsByTaskId;

public record GetCommentsByTaskIdQuery(Guid TaskId) : IRequest<IReadOnlyList<CommentDto>>;
