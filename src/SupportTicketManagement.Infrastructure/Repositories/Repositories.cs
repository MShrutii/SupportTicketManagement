using Microsoft.EntityFrameworkCore;
using SupportTicketManagement.Core.DTOs;
using SupportTicketManagement.Core.Entities;
using SupportTicketManagement.Core.Interfaces;
using SupportTicketManagement.Infrastructure.Data;

namespace SupportTicketManagement.Infrastructure.Repositories;

public class UserRepository(AppDbContext dbContext) : IUserRepository
{
    public async Task<IReadOnlyList<User>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await dbContext.Users.AsNoTracking().OrderBy(u => u.Name).ToListAsync(cancellationToken);

    public async Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        await dbContext.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
}

public class TicketRepository(AppDbContext dbContext) : ITicketRepository
{
    public async Task<Ticket> AddAsync(Ticket ticket, CancellationToken cancellationToken = default)
    {
        dbContext.Tickets.Add(ticket);
        await dbContext.SaveChangesAsync(cancellationToken);
        return ticket;
    }

    public async Task<IReadOnlyList<Ticket>> GetAllAsync(TicketListQuery? query = null, CancellationToken cancellationToken = default)
    {
        var tickets = dbContext.Tickets
            .AsNoTracking()
            .Include(t => t.CreatedBy)
            .Include(t => t.AssignedTo)
            .AsQueryable();

        if (query?.Statuses is { Count: > 0 })
        {
            tickets = tickets.Where(t => query.Statuses.Contains(t.Status));
        }

        if (query?.Priorities is { Count: > 0 })
        {
            tickets = tickets.Where(t => query.Priorities.Contains(t.Priority));
        }

        if (query?.AssignedToIds is { Count: > 0 })
        {
            var includeUnassigned = query.AssignedToIds.Contains(0);
            var assigneeIds = query.AssignedToIds.Where(id => id != 0).ToList();

            tickets = tickets.Where(t =>
                (includeUnassigned && t.AssignedToId == null) ||
                (t.AssignedToId != null && assigneeIds.Contains(t.AssignedToId.Value)));
        }

        if (query?.CreatedByIds is { Count: > 0 })
        {
            tickets = tickets.Where(t => query.CreatedByIds.Contains(t.CreatedById));
        }

        if (!string.IsNullOrWhiteSpace(query?.Search))
        {
            var term = query.Search.Trim().ToLower();
            tickets = tickets.Where(t =>
                t.Title.ToLower().Contains(term) || t.Description.ToLower().Contains(term));
        }

        return await tickets
            .OrderByDescending(t => t.UpdatedAt)
            .ThenByDescending(t => t.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<Ticket?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        await dbContext.Tickets
            .AsNoTracking()
            .Include(t => t.CreatedBy)
            .Include(t => t.AssignedTo)
            .Include(t => t.Comments)
                .ThenInclude(c => c.CreatedBy)
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

    public async Task<Ticket?> GetByIdForUpdateAsync(int id, CancellationToken cancellationToken = default) =>
        await dbContext.Tickets
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

    public async Task<Ticket> UpdateAsync(Ticket ticket, CancellationToken cancellationToken = default)
    {
        ticket.UpdatedAt = DateTime.UtcNow;
        await dbContext.SaveChangesAsync(cancellationToken);
        return ticket;
    }
}

public class CommentRepository(AppDbContext dbContext) : ICommentRepository
{
    public async Task<Comment> AddAsync(Comment comment, CancellationToken cancellationToken = default)
    {
        dbContext.Comments.Add(comment);
        await dbContext.SaveChangesAsync(cancellationToken);
        return comment;
    }
}
