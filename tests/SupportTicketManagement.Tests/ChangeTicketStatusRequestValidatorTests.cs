using FluentValidation.TestHelper;
using SupportTicketManagement.Api.Validators;
using SupportTicketManagement.Core.DTOs;
using SupportTicketManagement.Core.Enums;

namespace SupportTicketManagement.Tests;

public class ChangeTicketStatusRequestValidatorTests
{
    private readonly ChangeTicketStatusRequestValidator _validator = new();

    [Theory]
    [InlineData((TicketStatus)0)]
    [InlineData((TicketStatus)99)]
    public void Should_Have_Error_When_Status_Is_Invalid(TicketStatus status)
    {
        var request = new ChangeTicketStatusRequest(status);
        var result = _validator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.Status);
    }

    [Theory]
    [InlineData(TicketStatus.Open)]
    [InlineData(TicketStatus.InProgress)]
    [InlineData(TicketStatus.Resolved)]
    [InlineData(TicketStatus.Closed)]
    public void Should_Not_Have_Error_When_Status_Is_Valid(TicketStatus status)
    {
        var request = new ChangeTicketStatusRequest(status);
        var result = _validator.TestValidate(request);
        result.ShouldNotHaveValidationErrorFor(x => x.Status);
    }
}
