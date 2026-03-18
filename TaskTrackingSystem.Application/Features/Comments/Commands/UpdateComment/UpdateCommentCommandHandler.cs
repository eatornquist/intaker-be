using MediatR;
using TaskTrackingSystem.Application.Common.Exceptions;
using TaskTrackingSystem.Application.Common.Interfaces;
using TaskTrackingSystem.Application.Features.Comments.DTOs;
using TaskTrackingSystem.Domain.Repositories;

namespace TaskTrackingSystem.Application.Features.Comments.Commands.UpdateComment;

public class UpdateCommentCommandHandler : IRequestHandler<UpdateCommentCommand, CommentDto>
{
    private readonly ICommentRepository _commentRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public UpdateCommentCommandHandler(
        ICommentRepository commentRepository,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
    {
        _commentRepository = commentRepository;
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<CommentDto> Handle(UpdateCommentCommand request, CancellationToken cancellationToken)
    {
        var comment = await _commentRepository.GetByIdWithAuthorAsync(request.CommentId, cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Entities.Comment), request.CommentId);

        if (comment.TaskId != request.TaskId)
            throw new NotFoundException(nameof(Domain.Entities.Comment), request.CommentId);

        if (comment.AuthorId != _currentUserService.UserId)
            throw new UnauthorizedAccessException("You can only edit your own comments.");

        comment.Content = request.Content;
        _commentRepository.Update(comment);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new CommentDto(
            comment.Id,
            comment.TaskId,
            comment.ParentCommentId,
            comment.AuthorId,
            $"{comment.Author.FirstName} {comment.Author.LastName}",
            comment.Content,
            comment.CreatedAtUtc,
            comment.UpdatedAtUtc);
    }
}
