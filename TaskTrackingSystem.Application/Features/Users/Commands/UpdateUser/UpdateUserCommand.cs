using MediatR;
using TaskTrackingSystem.Application.Features.Users.DTOs;

namespace TaskTrackingSystem.Application.Features.Users.Commands.UpdateUser;

public record UpdateUserCommand(
    Guid Id,
    string FirstName,
    string LastName,
    IReadOnlyList<Guid>? TeamIds) : IRequest<UserDto>;
