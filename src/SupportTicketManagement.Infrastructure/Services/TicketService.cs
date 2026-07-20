using SupportTicketManagement.Core.DTOs;
using SupportTicketManagement.Core.Entities;
using SupportTicketManagement.Core.Enums;
using SupportTicketManagement.Core.Exceptions;
using SupportTicketManagement.Core.Interfaces;
using SupportTicketManagement.Core.Services;

namespace SupportTicketManagement.Infrastructure.Services;

public class TicketService(
    ITicketRepository ticketRepository,
    ICommentRepository commentRepository,
    IUserRepository userRepository) : ITicketService
{
    public async Task<TicketResponse> CreateAsync(CreateTicketRequest request, CancellationToken cancellationToken = default)
    {
        var creator = await userRepository.GetByIdAsync(request.CreatedById, cancellationToken)
            ?? throw new KeyNotFoundException($"User with id {request.CreatedById} was not found.");

        User? assignee = null;
        if (request.AssignedToId.HasValue)
        {
            assignee = await userRepository.GetByIdAsync(request.AssignedToId.Value, cancellationToken)
                ?? throw new KeyNotFoundException($"User with id {request.AssignedToId} was not found.");
        }

        var now = DateTime.UtcNow;
        var ticket = new Ticket
        {
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            Priority = request.Priority,
            Status = TicketStatus.New,
            AssignedToId = assignee?.Id,
            CreatedById = creator.Id,
            CreatedAt = now,
            UpdatedAt = now
        };

        var saved = await ticketRepository.AddAsync(ticket, cancellationToken);

        return new TicketResponse(
            saved.Id,
            saved.Title,
            saved.Description,
            saved.Priority,
            saved.Status,
            saved.AssignedToId,
            assignee?.Name,
            saved.CreatedById,
            creator.Name,
            saved.CreatedAt,
            saved.UpdatedAt);
    }

    public async Task<IReadOnlyList<TicketListItemResponse>> ListAsync(TicketListQuery? query = null, CancellationToken cancellationToken = default)
    {
        var tickets = await ticketRepository.GetAllAsync(query, cancellationToken);

        return (IReadOnlyList<TicketListItemResponse>)tickets
            .Select(t => new TicketListItemResponse(
                t.Id,
                t.Title,
                t.Priority,
                t.Status,
                t.AssignedTo?.Name,
                t.CreatedBy.Name,
                t.CreatedAt,
                t.UpdatedAt))
            .ToList();
    }

    public async Task<TicketDetailResponse> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var ticket = await ticketRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"Ticket with id {id} was not found.");

        return MapToDetail(ticket);
    }

    public async Task<TicketDetailResponse> UpdateAsync(int id, UpdateTicketRequest request, CancellationToken cancellationToken = default)
    {
        var ticket = await ticketRepository.GetByIdForUpdateAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"Ticket with id {id} was not found.");

        if (request.AssignedToId.HasValue)
        {
            _ = await userRepository.GetByIdAsync(request.AssignedToId.Value, cancellationToken)
                ?? throw new KeyNotFoundException($"User with id {request.AssignedToId} was not found.");
        }

        ticket.Title = request.Title.Trim();
        ticket.Description = request.Description.Trim();
        ticket.Priority = request.Priority;
        ticket.AssignedToId = request.AssignedToId;

        await ticketRepository.UpdateAsync(ticket, cancellationToken);

        var refreshed = await ticketRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"Ticket with id {id} was not found.");

        return MapToDetail(refreshed);
    }

    public async Task<TicketDetailResponse> ChangeStatusAsync(int id, ChangeTicketStatusRequest request, CancellationToken cancellationToken = default)
    {
        var ticket = await ticketRepository.GetByIdForUpdateAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"Ticket with id {id} was not found.");

        if (!TicketStatusStateMachine.CanTransition(ticket.Status, request.Status))
        {
            throw new InvalidStatusTransitionException(ticket.Status, request.Status);
        }

        ticket.Status = request.Status;
        await ticketRepository.UpdateAsync(ticket, cancellationToken);

        var refreshed = await ticketRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"Ticket with id {id} was not found.");

        return MapToDetail(refreshed);
    }

    public async Task<TicketDetailResponse> AddCommentAsync(int ticketId, CreateCommentRequest request, CancellationToken cancellationToken = default)
    {
        var ticket = await ticketRepository.GetByIdForUpdateAsync(ticketId, cancellationToken)
            ?? throw new KeyNotFoundException($"Ticket with id {ticketId} was not found.");

        var author = await userRepository.GetByIdAsync(request.CreatedById, cancellationToken)
            ?? throw new KeyNotFoundException($"User with id {request.CreatedById} was not found.");

        var comment = new Comment
        {
            TicketId = ticketId,
            Message = request.Message.Trim(),
            CreatedById = author.Id,
            CreatedAt = DateTime.UtcNow
        };

        await commentRepository.AddAsync(comment, cancellationToken);
        await ticketRepository.UpdateAsync(ticket, cancellationToken);

        var refreshed = await ticketRepository.GetByIdAsync(ticketId, cancellationToken)
            ?? throw new KeyNotFoundException($"Ticket with id {ticketId} was not found.");

        return MapToDetail(refreshed);
    }

    private static TicketDetailResponse MapToDetail(Ticket ticket) =>
        new(
            ticket.Id,
            ticket.Title,
            ticket.Description,
            ticket.Priority,
            ticket.Status,
            ticket.AssignedToId,
            ticket.AssignedTo?.Name,
            ticket.CreatedById,
            ticket.CreatedBy.Name,
            ticket.CreatedAt,
            ticket.UpdatedAt,
            ticket.Comments
                .OrderBy(c => c.CreatedAt)
                .Select(c => new CommentResponse(c.Id, c.Message, c.CreatedBy.Name, c.CreatedAt))
                .ToList(),
            TicketStatusStateMachine.GetAllowedTransitions(ticket.Status).ToList());
}
