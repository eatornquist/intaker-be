using MediatR;

namespace TaskTrackingSystem.Application.Features.Comments.Commands.DeleteComment;

public record DeleteCommentCommand(Guid TaskId, Guid CommentId) : IRequest;
