using FluentValidation.TestHelper;
using SupportTicketManagement.Api.Validators;
using SupportTicketManagement.Core.DTOs;
using SupportTicketManagement.Core.Enums;

namespace SupportTicketManagement.Tests;

public class CreateTicketRequestValidatorTests
{
    private readonly CreateTicketRequestValidator _validator = new();

    [Fact]
    public void Should_Have_Error_When_Title_Is_Empty()
    {
        var request = new CreateTicketRequest("", "Description", TicketPriority.Medium, 1, null);
        var result = _validator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.Title);
    }

    [Fact]
    public void Should_Have_Error_When_Description_Is_Empty()
    {
        var request = new CreateTicketRequest("Title", "", TicketPriority.Medium, 1, null);
        var result = _validator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.Description);
    }

    [Fact]
    public void Should_Have_Error_When_Title_Is_Whitespace()
    {
        var request = new CreateTicketRequest("   ", "Description", TicketPriority.Medium, 1, null);
        var result = _validator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.Title);
    }

    [Fact]
    public void Should_Have_Error_When_CreatedById_Is_Invalid()
    {
        var request = new CreateTicketRequest("Title", "Description", TicketPriority.Medium, 0, null);
        var result = _validator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.CreatedById);
    }

    [Fact]
    public void Should_Have_Error_When_Priority_Is_Invalid()
    {
        var request = new CreateTicketRequest("Title", "Description", (TicketPriority)99, 1, null);
        var result = _validator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.Priority);
    }

    [Fact]
    public void Should_Not_Have_Error_When_Request_Is_Valid()
    {
        var request = new CreateTicketRequest("Printer issue", "Cannot print", TicketPriority.High, 1, 2);
        var result = _validator.TestValidate(request);
        result.ShouldNotHaveAnyValidationErrors();
    }
}
