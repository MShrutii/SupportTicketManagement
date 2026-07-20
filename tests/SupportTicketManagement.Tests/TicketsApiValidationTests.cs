using System.Net;
using System.Net.Http.Json;

namespace SupportTicketManagement.Tests;

public class TicketsApiValidationTests(TicketsApiValidationTestFactory factory) : IClassFixture<TicketsApiValidationTestFactory>
{
    [Fact]
    public async Task CreateTicket_Returns400_WhenTitleMissing()
    {
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/tickets", new
        {
            title = "",
            description = "Valid description",
            priority = 2,
            createdById = 3
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        await AssertValidationErrorAsync(response, "Title");
    }

    [Fact]
    public async Task CreateTicket_Returns400_WhenPriorityInvalid()
    {
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/tickets", new
        {
            title = "Printer issue",
            description = "Valid description",
            priority = 99,
            createdById = 3
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        await AssertValidationErrorAsync(response, "Priority");
    }

    [Fact]
    public async Task UpdateTicket_Returns400_WhenDescriptionWhitespace()
    {
        using var client = factory.CreateClient();

        var response = await client.PutAsJsonAsync("/api/tickets/1", new
        {
            title = "Updated title",
            description = "   ",
            priority = 2,
            assignedToId = (int?)null
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        await AssertValidationErrorAsync(response, "Description");
    }

    [Fact]
    public async Task ChangeStatus_Returns400_WhenStatusInvalid()
    {
        using var client = factory.CreateClient();

        var response = await client.PatchAsJsonAsync("/api/tickets/1/status", new
        {
            status = 99
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        await AssertValidationErrorAsync(response, "Status");
    }

    [Fact]
    public async Task AddComment_Returns400_WhenMessageMissing()
    {
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/tickets/1/comments", new
        {
            message = "",
            createdById = 2
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        await AssertValidationErrorAsync(response, "Message");
    }

    private static async Task AssertValidationErrorAsync(HttpResponseMessage response, string fieldName)
    {
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.NotNull(problem);
        Assert.Equal(400, problem.Status);
        Assert.NotNull(problem.Errors);
        Assert.Contains(problem.Errors.Keys, key => key.Contains(fieldName, StringComparison.OrdinalIgnoreCase));
    }

    private sealed class ValidationProblemDetails
    {
        public int? Status { get; set; }
        public string? Title { get; set; }
        public Dictionary<string, string[]>? Errors { get; set; }
    }
}
