using Microsoft.EntityFrameworkCore;
using SupportTicketManagement.Core.DTOs;
using SupportTicketManagement.Core.Enums;
using SupportTicketManagement.Core.Exceptions;
using SupportTicketManagement.Infrastructure.Data;
using SupportTicketManagement.Infrastructure.Repositories;
using SupportTicketManagement.Infrastructure.Services;

namespace SupportTicketManagement.Tests;

public class TicketServiceTests
{
    [Fact]
    public async Task CreateAsync_PersistsTicket_WithNewStatus()
    {
        await using var dbContext = CreateDbContext();
        var service = CreateService(dbContext);

        var request = new CreateTicketRequest(
            "VPN not connecting",
            "User cannot connect to VPN from home office.",
            TicketPriority.High,
            CreatedById: 3,
            AssignedToId: 2);

        var response = await service.CreateAsync(request);

        Assert.True(response.Id > 0);
        Assert.Equal(TicketStatus.New, response.Status);
        Assert.Equal("Bob Agent", response.AssignedToName);
        Assert.Equal("Carol User", response.CreatedByName);

        var saved = await dbContext.Tickets.SingleAsync();
        Assert.Equal("VPN not connecting", saved.Title);
    }

    [Fact]
    public async Task ListAsync_ReturnsTickets_OrderedByUpdatedAtDescending()
    {
        await using var dbContext = CreateDbContext();
        var service = CreateService(dbContext);

        await service.CreateAsync(new CreateTicketRequest("Older ticket", "First", TicketPriority.Low, 3, null));
        await Task.Delay(10);
        await service.CreateAsync(new CreateTicketRequest("Newer ticket", "Second", TicketPriority.High, 3, 2));

        var tickets = await service.ListAsync();

        Assert.Equal(2, tickets.Count);
        Assert.Equal("Newer ticket", tickets[0].Title);
        Assert.Equal("Older ticket", tickets[1].Title);
        Assert.Equal("Bob Agent", tickets[0].AssignedToName);
        Assert.Equal("Carol User", tickets[0].CreatedByName);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsTicketDetail_WithComments()
    {
        await using var dbContext = CreateDbContext();
        var service = CreateService(dbContext);

        var created = await service.CreateAsync(new CreateTicketRequest(
            "Printer jam",
            "Paper stuck in tray 2.",
            TicketPriority.Medium,
            CreatedById: 3,
            AssignedToId: 2));

        var detail = await service.GetByIdAsync(created.Id);

        Assert.Equal("Printer jam", detail.Title);
        Assert.Equal("Paper stuck in tray 2.", detail.Description);
        Assert.Equal("Bob Agent", detail.AssignedToName);
        Assert.Empty(detail.Comments);
    }

    [Fact]
    public async Task GetByIdAsync_Throws_WhenTicketNotFound()
    {
        await using var dbContext = CreateDbContext();
        var service = CreateService(dbContext);

        await Assert.ThrowsAsync<KeyNotFoundException>(() => service.GetByIdAsync(999));
    }

    [Fact]
    public async Task UpdateAsync_UpdatesTicketFields_AndUpdatedAt()
    {
        await using var dbContext = CreateDbContext();
        var service = CreateService(dbContext);

        var created = await service.CreateAsync(new CreateTicketRequest(
            "Original title",
            "Original description",
            TicketPriority.Low,
            CreatedById: 3,
            AssignedToId: null));

        await Task.Delay(10);

        var updated = await service.UpdateAsync(created.Id, new UpdateTicketRequest(
            "Updated title",
            "Updated description",
            TicketPriority.Critical,
            AssignedToId: 2));

        Assert.Equal("Updated title", updated.Title);
        Assert.Equal("Updated description", updated.Description);
        Assert.Equal(TicketPriority.Critical, updated.Priority);
        Assert.Equal("Bob Agent", updated.AssignedToName);
        Assert.True(updated.UpdatedAt >= created.UpdatedAt);
    }

    [Fact]
    public async Task UpdateAsync_Throws_WhenTicketNotFound()
    {
        await using var dbContext = CreateDbContext();
        var service = CreateService(dbContext);

        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            service.UpdateAsync(999, new UpdateTicketRequest("Title", "Description", TicketPriority.Low, null)));
    }

    [Fact]
    public async Task ChangeStatusAsync_UpdatesStatus_WhenTransitionIsValid()
    {
        await using var dbContext = CreateDbContext();
        var service = CreateService(dbContext);

        var created = await service.CreateAsync(new CreateTicketRequest(
            "Status test",
            "Description",
            TicketPriority.Medium,
            CreatedById: 3,
            AssignedToId: null));

        var updated = await service.ChangeStatusAsync(created.Id, new ChangeTicketStatusRequest(TicketStatus.Open));

        Assert.Equal(TicketStatus.Open, updated.Status);
        Assert.Contains(TicketStatus.InProgress, updated.AllowedStatusTransitions);
        Assert.Contains(TicketStatus.Resolved, updated.AllowedStatusTransitions);
    }

    [Fact]
    public async Task ChangeStatusAsync_Throws_WhenTransitionIsInvalid()
    {
        await using var dbContext = CreateDbContext();
        var service = CreateService(dbContext);

        var created = await service.CreateAsync(new CreateTicketRequest(
            "Status test",
            "Description",
            TicketPriority.Medium,
            CreatedById: 3,
            AssignedToId: null));

        await Assert.ThrowsAsync<InvalidStatusTransitionException>(() =>
            service.ChangeStatusAsync(created.Id, new ChangeTicketStatusRequest(TicketStatus.Resolved)));
    }

    [Fact]
    public async Task AddCommentAsync_AddsComment_AndUpdatesTicketTimestamp()
    {
        await using var dbContext = CreateDbContext();
        var service = CreateService(dbContext);

        var created = await service.CreateAsync(new CreateTicketRequest(
            "Comment test",
            "Description",
            TicketPriority.Medium,
            CreatedById: 3,
            AssignedToId: null));

        await Task.Delay(10);

        var updated = await service.AddCommentAsync(created.Id, new CreateCommentRequest(
            "Customer called back with more details.",
            CreatedById: 2));

        Assert.Single(updated.Comments);
        Assert.Equal("Customer called back with more details.", updated.Comments[0].Message);
        Assert.Equal("Bob Agent", updated.Comments[0].CreatedByName);
        Assert.True(updated.UpdatedAt >= created.UpdatedAt);
    }

    [Fact]
    public async Task AddCommentAsync_Throws_WhenTicketNotFound()
    {
        await using var dbContext = CreateDbContext();
        var service = CreateService(dbContext);

        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            service.AddCommentAsync(999, new CreateCommentRequest("Hello", 2)));
    }

    [Fact]
    public async Task ListAsync_FiltersByStatus()
    {
        await using var dbContext = CreateDbContext();
        var service = CreateService(dbContext);

        var newTicket = await service.CreateAsync(new CreateTicketRequest("New item", "Desc", TicketPriority.Low, 3, null));
        await service.ChangeStatusAsync(newTicket.Id, new ChangeTicketStatusRequest(TicketStatus.Open));
        await service.CreateAsync(new CreateTicketRequest("Still new", "Desc", TicketPriority.Low, 3, null));

        var openTickets = await service.ListAsync(new TicketListQuery(Statuses: [TicketStatus.Open]));

        Assert.Single(openTickets);
        Assert.Equal("New item", openTickets[0].Title);
        Assert.Equal(TicketStatus.Open, openTickets[0].Status);
    }

    [Fact]
    public async Task ListAsync_FiltersByKeyword_InTitleOrDescription()
    {
        await using var dbContext = CreateDbContext();
        var service = CreateService(dbContext);

        await service.CreateAsync(new CreateTicketRequest("VPN outage", "Network issue", TicketPriority.High, 3, null));
        await service.CreateAsync(new CreateTicketRequest("Printer jam", "Paper stuck in tray", TicketPriority.Low, 3, null));

        var vpnTickets = await service.ListAsync(new TicketListQuery(Search: "vpn"));
        var trayTickets = await service.ListAsync(new TicketListQuery(Search: "tray"));

        Assert.Single(vpnTickets);
        Assert.Equal("VPN outage", vpnTickets[0].Title);
        Assert.Single(trayTickets);
        Assert.Equal("Printer jam", trayTickets[0].Title);
    }

    [Fact]
    public async Task ListAsync_Search_IsCaseInsensitive()
    {
        await using var dbContext = CreateDbContext();
        var service = CreateService(dbContext);

        await service.CreateAsync(new CreateTicketRequest("VPN outage", "Network issue", TicketPriority.High, 3, null));

        var results = await service.ListAsync(new TicketListQuery(Search: "VPN"));
        var lowerResults = await service.ListAsync(new TicketListQuery(Search: "vpn"));
        var mixedResults = await service.ListAsync(new TicketListQuery(Search: "VpN"));

        Assert.Single(results);
        Assert.Single(lowerResults);
        Assert.Single(mixedResults);
        Assert.Equal("VPN outage", results[0].Title);
    }

    [Fact]
    public async Task ListAsync_FiltersByKeywordAndStatus()
    {
        await using var dbContext = CreateDbContext();
        var service = CreateService(dbContext);

        var ticket = await service.CreateAsync(new CreateTicketRequest("VPN outage", "Network issue", TicketPriority.High, 3, null));
        await service.ChangeStatusAsync(ticket.Id, new ChangeTicketStatusRequest(TicketStatus.Open));
        await service.CreateAsync(new CreateTicketRequest("VPN config", "Still new", TicketPriority.Low, 3, null));

        var results = await service.ListAsync(new TicketListQuery(Search: "vpn", Statuses: [TicketStatus.Open]));

        Assert.Single(results);
        Assert.Equal("VPN outage", results[0].Title);
        Assert.Equal(TicketStatus.Open, results[0].Status);
    }

    [Fact]
    public async Task ListAsync_FiltersByMultiplePrioritiesAndAssignee()
    {
        await using var dbContext = CreateDbContext();
        var service = CreateService(dbContext);

        await service.CreateAsync(new CreateTicketRequest("Low unassigned", "Desc", TicketPriority.Low, 3, null));
        await service.CreateAsync(new CreateTicketRequest("High assigned", "Desc", TicketPriority.High, 3, 2));
        await service.CreateAsync(new CreateTicketRequest("Medium assigned", "Desc", TicketPriority.Medium, 3, 2));

        var results = await service.ListAsync(new TicketListQuery(
            Priorities: [TicketPriority.High, TicketPriority.Medium],
            AssignedToIds: [2]));

        Assert.Equal(2, results.Count);
        Assert.Contains(results, t => t.Title == "High assigned");
        Assert.Contains(results, t => t.Title == "Medium assigned");
    }

    [Fact]
    public async Task ListAsync_FiltersUnassignedAssignee()
    {
        await using var dbContext = CreateDbContext();
        var service = CreateService(dbContext);

        await service.CreateAsync(new CreateTicketRequest("Unassigned ticket", "Desc", TicketPriority.Low, 3, null));
        await service.CreateAsync(new CreateTicketRequest("Assigned ticket", "Desc", TicketPriority.Low, 3, 2));

        var results = await service.ListAsync(new TicketListQuery(AssignedToIds: [0]));

        Assert.Single(results);
        Assert.Equal("Unassigned ticket", results[0].Title);
    }

    private static TicketService CreateService(AppDbContext dbContext) =>
        new(
            new TicketRepository(dbContext),
            new CommentRepository(dbContext),
            new UserRepository(dbContext));

    private static AppDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var dbContext = new AppDbContext(options);
        dbContext.Database.EnsureCreated();
        return dbContext;
    }
}
