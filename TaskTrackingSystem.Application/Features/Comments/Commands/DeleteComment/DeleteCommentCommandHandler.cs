using MediatR;
using TaskTrackingSystem.Application.Common.Exceptions;
using TaskTrackingSystem.Application.Common.Interfaces;
using TaskTrackingSystem.Domain.Repositories;

namespace TaskTrackingSystem.Application.Features.Comments.Commands.DeleteComment;

public class DeleteCommentCommandHandler : IRequestHandler<DeleteCommentCommand>
{
    private readonly ICommentRepository _commentRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public DeleteCommentCommandHandler(
        ICommentRepository commentRepository,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
    {
        _commentRepository = commentRepository;
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task Handle(DeleteCommentCommand request, CancellationToken cancellationToken)
    {
        var comment = await _commentRepository.GetByIdAsync(request.CommentId, cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Entities.Comment), request.CommentId);

        if (comment.TaskId != request.TaskId)
            throw new NotFoundException(nameof(Domain.Entities.Comment), request.CommentId);

        if (comment.AuthorId != _currentUserService.UserId && !_currentUserService.IsAdmin)
            throw new UnauthorizedAccessException("You do not have permission to delete this comment.");

        // SQL Server does not allow a cascading self-ref FK alongside the TaskId cascade,
        // so replies are removed explicitly before the parent.
        var replies = await _commentRepository.GetRepliesByParentIdAsync(comment.Id, cancellationToken);
        foreach (var reply in replies)
            _commentRepository.Remove(reply);

        _commentRepository.Remove(comment);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
