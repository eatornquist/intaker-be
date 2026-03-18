using FluentValidation.Results;
using MediatR;
using TaskTrackingSystem.Application.Common.Exceptions;
using TaskTrackingSystem.Application.Common.Interfaces;
using TaskTrackingSystem.Application.Features.Comments.DTOs;
using TaskTrackingSystem.Domain.Entities;
using TaskTrackingSystem.Domain.Repositories;

namespace TaskTrackingSystem.Application.Features.Comments.Commands.CreateComment;

public class CreateCommentCommandHandler : IRequestHandler<CreateCommentCommand, CommentDto>
{
    private readonly ICommentRepository _commentRepository;
    private readonly ISprintTaskRepository _taskRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public CreateCommentCommandHandler(
        ICommentRepository commentRepository,
        ISprintTaskRepository taskRepository,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
    {
        _commentRepository = commentRepository;
        _taskRepository = taskRepository;
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<CommentDto> Handle(CreateCommentCommand request, CancellationToken cancellationToken)
    {
        var task = await _taskRepository.GetByIdAsync(request.TaskId, cancellationToken)
            ?? throw new NotFoundException(nameof(SprintTask), request.TaskId);

        if (request.ParentCommentId.HasValue)
        {
            var parent = await _commentRepository.GetByIdAsync(request.ParentCommentId.Value, cancellationToken)
                ?? throw new ValidationException(new[]
                {
                    new ValidationFailure(nameof(request.ParentCommentId), "Parent comment not found.")
                });

            if (parent.TaskId != request.TaskId)
                throw new ValidationException(new[]
                {
                    new ValidationFailure(nameof(request.ParentCommentId), "Parent comment does not belong to this task.")
                });

            if (parent.ParentCommentId.HasValue)
                throw new ValidationException(new[]
                {
                    new ValidationFailure(nameof(request.ParentCommentId), "Cannot reply to a reply. Only one level of threading is allowed.")
                });
        }

        var comment = new Comment
        {
            Id = Guid.NewGuid(),
            TaskId = task.Id,
            ParentCommentId = request.ParentCommentId,
            AuthorId = _currentUserService.UserId,
            Content = request.Content
        };

        await _commentRepository.AddAsync(comment, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var saved = await _commentRepository.GetByIdWithAuthorAsync(comment.Id, cancellationToken)
            ?? throw new InvalidOperationException("Failed to retrieve created comment.");

        return new CommentDto(
            saved.Id,
            saved.TaskId,
            saved.ParentCommentId,
            saved.AuthorId,
            $"{saved.Author.FirstName} {saved.Author.LastName}",
            saved.Content,
            saved.CreatedAtUtc,
            saved.UpdatedAtUtc);
    }
}
