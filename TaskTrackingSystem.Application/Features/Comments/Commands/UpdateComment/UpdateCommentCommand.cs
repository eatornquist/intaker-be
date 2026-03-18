using MediatR;
using TaskTrackingSystem.Application.Features.Comments.DTOs;

namespace TaskTrackingSystem.Application.Features.Comments.Commands.UpdateComment;

public record UpdateCommentCommand(Guid TaskId, Guid CommentId, string Content) : IRequest<CommentDto>;
