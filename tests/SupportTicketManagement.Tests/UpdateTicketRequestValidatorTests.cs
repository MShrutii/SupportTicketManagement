using FluentValidation.TestHelper;
using SupportTicketManagement.Api.Validators;
using SupportTicketManagement.Core.DTOs;
using SupportTicketManagement.Core.Enums;

namespace SupportTicketManagement.Tests;

public class UpdateTicketRequestValidatorTests
{
    private readonly UpdateTicketRequestValidator _validator = new();

    [Fact]
    public void Should_Have_Error_When_Title_Is_Empty()
    {
        var request = new UpdateTicketRequest("", "Description", TicketPriority.Medium, null);
        var result = _validator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.Title);
    }

    [Fact]
    public void Should_Not_Have_Error_When_Request_Is_Valid()
    {
        var request = new UpdateTicketRequest("Updated title", "Updated description", TicketPriority.High, 2);
        var result = _validator.TestValidate(request);
        result.ShouldNotHaveAnyValidationErrors();
    }
}
