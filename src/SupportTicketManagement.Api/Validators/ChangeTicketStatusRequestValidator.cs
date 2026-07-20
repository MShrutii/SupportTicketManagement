using FluentValidation;
using SupportTicketManagement.Core.DTOs;

namespace SupportTicketManagement.Api.Validators;

public class ChangeTicketStatusRequestValidator : AbstractValidator<ChangeTicketStatusRequest>
{
    public ChangeTicketStatusRequestValidator()
    {
        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("Status must be a valid value.");
    }
}
