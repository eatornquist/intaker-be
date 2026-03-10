using FluentValidation;

namespace TaskTrackingSystem.Application.Features.Sprints.Commands.DeleteSprint;

public class DeleteSprintCommandValidator : AbstractValidator<DeleteSprintCommand>
{
    public DeleteSprintCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}