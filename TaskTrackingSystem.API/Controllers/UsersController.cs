using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskTrackingSystem.API.Middleware;
using TaskTrackingSystem.Application.Features.Users.Commands.UpdateUser;
using TaskTrackingSystem.Application.Features.Users.DTOs;
using TaskTrackingSystem.Application.Features.Users.Queries.GetUsers;

namespace TaskTrackingSystem.API.Controllers;

/// <summary>
/// User management endpoints. Admin only.
/// Provides read access to all user accounts in the system.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
[Produces("application/json")]
public class UsersController : ControllerBase
{
    private readonly ISender _sender;

    public UsersController(ISender sender)
    {
        _sender = sender;
    }

    /// <summary>
    /// Get all users in the system. Admin only.
    /// </summary>
    /// <remarks>
    /// Returns all registered users with their profile details, role, and team assignment.
    /// Useful for admin dashboards and user assignment workflows (e.g. adding members to teams, assigning tasks).
    ///
    /// Sensitive fields such as password hashes are never included in the response.
    /// </remarks>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A list of all users.</returns>
    /// <response code="200">Returns all users.</response>
    /// <response code="401">User is not authenticated.</response>
    /// <response code="403">User does not have the Admin role.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<UserDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetUsersQuery(), cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Update a user's first name, last name and team memberships. Admin only.
    /// </summary>
    /// <remarks>
    /// Replaces the user's first name, last name and the complete list of teams they belong to.
    /// The <c>teamIds</c> array is treated as the desired **final state** — teams not present in the
    /// array are removed, and new team IDs are added. Pass <c>null</c> or an empty array to unassign
    /// the user from all teams.
    ///
    /// Sample request:
    ///
    ///     PUT /api/users/3fa85f64-5717-4562-b3fc-2c963f66afa6
    ///     {
    ///         "firstName": "Jane",
    ///         "lastName": "Smith",
    ///         "teamIds": ["a1b2c3d4-0000-0000-0000-000000000001"]
    ///     }
    ///
    /// </remarks>
    /// <param name="id">The unique identifier of the user to update.</param>
    /// <param name="request">The fields to update.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The updated user.</returns>
    /// <response code="200">User updated successfully.</response>
    /// <response code="400">Validation failed (e.g. empty name).</response>
    /// <response code="401">User is not authenticated.</response>
    /// <response code="403">User does not have the Admin role.</response>
    /// <response code="404">User or one of the specified teams was not found.</response>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, UpdateUserRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new UpdateUserCommand(id, request.FirstName, request.LastName, request.TeamIds),
            cancellationToken);
        return Ok(result);
    }
}

public record UpdateUserRequest(string FirstName, string LastName, IReadOnlyList<Guid>? TeamIds);
