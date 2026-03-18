using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskTrackingSystem.API.Middleware;
using TaskTrackingSystem.Application.Features.Comments.Commands.CreateComment;
using TaskTrackingSystem.Application.Features.Comments.Commands.DeleteComment;
using TaskTrackingSystem.Application.Features.Comments.Commands.UpdateComment;
using TaskTrackingSystem.Application.Features.Comments.DTOs;
using TaskTrackingSystem.Application.Features.Comments.Queries.GetCommentsByTaskId;

namespace TaskTrackingSystem.API.Controllers;

/// <summary>
/// Manage comments on task cards.
/// Comments support single-level threading (replies to top-level comments).
/// Authors can edit and delete their own comments; admins can delete any comment.
/// </summary>
[ApiController]
[Route("api/Tasks/{taskId:guid}/comments")]
[Authorize]
[Produces("application/json")]
public class CommentsController : ControllerBase
{
    private readonly ISender _sender;

    public CommentsController(ISender sender)
    {
        _sender = sender;
    }

    /// <summary>
    /// Get all comments for a task.
    /// </summary>
    /// <param name="taskId">The unique identifier of the task.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A flat, chronologically-ordered list of comments. The FE groups replies client-side via parentCommentId.</returns>
    /// <response code="200">Returns the list of comments (may be empty).</response>
    /// <response code="401">User is not authenticated.</response>
    /// <response code="404">Task not found.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<CommentDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByTaskId(Guid taskId, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetCommentsByTaskIdQuery(taskId), cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Add a comment to a task.
    /// </summary>
    /// <remarks>
    /// Set <c>parentCommentId</c> to reply to an existing top-level comment.
    /// Replies to replies are not permitted (400).
    ///
    /// Sample request:
    ///
    ///     POST /api/Tasks/{taskId}/comments
    ///     {
    ///         "content": "This needs more detail.",
    ///         "parentCommentId": null
    ///     }
    ///
    /// </remarks>
    /// <param name="taskId">The unique identifier of the task.</param>
    /// <param name="request">Comment content and optional parent.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The newly created comment.</returns>
    /// <response code="201">Comment created successfully.</response>
    /// <response code="400">Validation failed (e.g. empty content, invalid parentCommentId).</response>
    /// <response code="401">User is not authenticated.</response>
    /// <response code="404">Task not found.</response>
    [HttpPost]
    [ProducesResponseType(typeof(CommentDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Create(Guid taskId, [FromBody] CreateCommentRequest request, CancellationToken cancellationToken)
    {
        var command = new CreateCommentCommand(taskId, request.Content, request.ParentCommentId);
        var result = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetByTaskId), new { taskId }, result);
    }

    /// <summary>
    /// Edit a comment's content.
    /// </summary>
    /// <remarks>
    /// Only the comment's author may edit it.
    /// </remarks>
    /// <param name="taskId">The unique identifier of the task.</param>
    /// <param name="commentId">The unique identifier of the comment.</param>
    /// <param name="request">Updated content.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The updated comment.</returns>
    /// <response code="200">Comment updated successfully.</response>
    /// <response code="400">Validation failed.</response>
    /// <response code="401">User is not authenticated.</response>
    /// <response code="403">User is not the comment's author.</response>
    /// <response code="404">Comment or task not found.</response>
    [HttpPut("{commentId:guid}")]
    [ProducesResponseType(typeof(CommentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid taskId, Guid commentId, [FromBody] UpdateCommentRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdateCommentCommand(taskId, commentId, request.Content);
        var result = await _sender.Send(command, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Delete a comment (and its replies).
    /// </summary>
    /// <remarks>
    /// The comment's author or any admin may delete a comment.
    /// Deleting a top-level comment also deletes all replies to it.
    /// </remarks>
    /// <param name="taskId">The unique identifier of the task.</param>
    /// <param name="commentId">The unique identifier of the comment.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="204">Comment deleted successfully.</response>
    /// <response code="401">User is not authenticated.</response>
    /// <response code="403">User is not the author and does not have admin role.</response>
    /// <response code="404">Comment or task not found.</response>
    [HttpDelete("{commentId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid taskId, Guid commentId, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteCommentCommand(taskId, commentId), cancellationToken);
        return NoContent();
    }
}

public record CreateCommentRequest(string Content, Guid? ParentCommentId);
public record UpdateCommentRequest(string Content);
