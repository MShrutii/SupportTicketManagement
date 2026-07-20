using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SupportTicketManagement.Core.DTOs;
using SupportTicketManagement.Core.Enums;
using SupportTicketManagement.Infrastructure.Data;
using SupportTicketManagement.Infrastructure.Repositories;
using SupportTicketManagement.Infrastructure.Services;

namespace SupportTicketManagement.Tests;

public class SqlitePersistenceTests : IAsyncLifetime
{
    private string _databasePath = string.Empty;

    public Task InitializeAsync()
    {
        _databasePath = Path.Combine(Path.GetTempPath(), $"support-tickets-{Guid.NewGuid():N}.db");
        return Task.CompletedTask;
    }

    public Task DisposeAsync()
    {
        SqliteConnection.ClearAllPools();

        foreach (var path in new[] { _databasePath, $"{_databasePath}-shm", $"{_databasePath}-wal" })
        {
            if (File.Exists(path))
            {
                try
                {
                    File.Delete(path);
                }
                catch (IOException)
                {
                    // Best-effort cleanup for temp files on Windows.
                }
            }
        }

        return Task.CompletedTask;
    }

    [Fact]
    public async Task TicketsCommentsAndUsers_SurviveDatabaseRestart()
    {
        var connectionString = $"Data Source={_databasePath}";

        await using (var dbContext = CreateSqliteContext(connectionString))
        {
            await dbContext.Database.MigrateAsync();
            var service = CreateService(dbContext);

            var created = await service.CreateAsync(new CreateTicketRequest(
                "Persisted ticket",
                "Data should survive an API restart.",
                TicketPriority.High,
                CreatedById: 3,
                AssignedToId: 2));

            await service.AddCommentAsync(created.Id, new CreateCommentRequest(
                "Investigating the issue.",
                CreatedById: 2));

            await service.ChangeStatusAsync(created.Id, new ChangeTicketStatusRequest(TicketStatus.Open));
        }

        await using (var dbContext = CreateSqliteContext(connectionString))
        {
            var service = CreateService(dbContext);
            var userRepository = new UserRepository(dbContext);

            var tickets = await service.ListAsync();
            Assert.Single(tickets);
            Assert.Equal("Persisted ticket", tickets[0].Title);
            Assert.Equal(TicketStatus.Open, tickets[0].Status);
            Assert.Equal("Bob Agent", tickets[0].AssignedToName);

            var detail = await service.GetByIdAsync(tickets[0].Id);
            Assert.Single(detail.Comments);
            Assert.Equal("Investigating the issue.", detail.Comments[0].Message);
            Assert.Equal("Bob Agent", detail.Comments[0].CreatedByName);

            var users = await userRepository.GetAllAsync();
            Assert.Equal(4, users.Count);
            Assert.Contains(users, user => user.Email == "alice@support.local");
        }
    }

    [Fact]
    public void ResolveSqliteConnectionString_UsesAbsolutePathUnderContentRoot()
    {
        var contentRoot = Path.Combine(Path.GetTempPath(), "support-ticket-api");
        var connectionString = DatabaseConnection.ResolveSqliteConnectionString(
            "Data Source=supporttickets.db",
            contentRoot);

        var builder = new Microsoft.Data.Sqlite.SqliteConnectionStringBuilder(connectionString);
        Assert.Equal(Path.Combine(contentRoot, "supporttickets.db"), builder.DataSource);
    }

    private static AppDbContext CreateSqliteContext(string connectionString)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connectionString)
            .Options;

        return new AppDbContext(options);
    }

    private static TicketService CreateService(AppDbContext dbContext) =>
        new(
            new TicketRepository(dbContext),
            new CommentRepository(dbContext),
            new UserRepository(dbContext));
}
