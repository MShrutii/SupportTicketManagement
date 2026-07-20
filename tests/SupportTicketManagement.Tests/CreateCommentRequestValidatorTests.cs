using FluentValidation.TestHelper;
using SupportTicketManagement.Api.Validators;
using SupportTicketManagement.Core.DTOs;

namespace SupportTicketManagement.Tests;

public class CreateCommentRequestValidatorTests
{
    private readonly CreateCommentRequestValidator _validator = new();

    [Fact]
    public void Should_Have_Error_When_Message_Is_Empty()
    {
        var request = new CreateCommentRequest("", 1);
        var result = _validator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.Message);
    }

    [Fact]
    public void Should_Have_Error_When_CreatedById_Is_Invalid()
    {
        var request = new CreateCommentRequest("Note", 0);
        var result = _validator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.CreatedById);
    }

    [Fact]
    public void Should_Not_Have_Error_When_Request_Is_Valid()
    {
        var request = new CreateCommentRequest("Follow-up note", 2);
        var result = _validator.TestValidate(request);
        result.ShouldNotHaveAnyValidationErrors();
    }
}
