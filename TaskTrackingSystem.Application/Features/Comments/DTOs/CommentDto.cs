namespace TaskTrackingSystem.Application.Features.Comments.DTOs;

public record CommentDto(
    Guid Id,
    Guid TaskId,
    Guid? ParentCommentId,
    Guid AuthorId,
    string AuthorName,
    string Content,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc);
