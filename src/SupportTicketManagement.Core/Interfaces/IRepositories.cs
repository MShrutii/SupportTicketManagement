using SupportTicketManagement.Core.DTOs;
using SupportTicketManagement.Core.Entities;

namespace SupportTicketManagement.Core.Interfaces;

public interface ITicketService
{
    Task<TicketResponse> CreateAsync(CreateTicketRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TicketListItemResponse>> ListAsync(TicketListQuery? query = null, CancellationToken cancellationToken = default);
    Task<TicketDetailResponse> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<TicketDetailResponse> UpdateAsync(int id, UpdateTicketRequest request, CancellationToken cancellationToken = default);
    Task<TicketDetailResponse> ChangeStatusAsync(int id, ChangeTicketStatusRequest request, CancellationToken cancellationToken = default);
    Task<TicketDetailResponse> AddCommentAsync(int ticketId, CreateCommentRequest request, CancellationToken cancellationToken = default);
}

public interface ICommentRepository
{
    Task<Comment> AddAsync(Comment comment, CancellationToken cancellationToken = default);
}

public interface IUserRepository
{
    Task<IReadOnlyList<User>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
}

public interface ITicketRepository
{
    Task<Ticket> AddAsync(Ticket ticket, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Ticket>> GetAllAsync(TicketListQuery? query = null, CancellationToken cancellationToken = default);
    Task<Ticket?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Ticket?> GetByIdForUpdateAsync(int id, CancellationToken cancellationToken = default);
    Task<Ticket> UpdateAsync(Ticket ticket, CancellationToken cancellationToken = default);
}
