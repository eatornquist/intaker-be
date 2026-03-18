using MediatR;
using TaskTrackingSystem.Application.Features.Comments.DTOs;

namespace TaskTrackingSystem.Application.Features.Comments.Commands.CreateComment;

public record CreateCommentCommand(Guid TaskId, string Content, Guid? ParentCommentId) : IRequest<CommentDto>;
