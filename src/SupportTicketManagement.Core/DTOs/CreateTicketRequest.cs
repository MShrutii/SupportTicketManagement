using SupportTicketManagement.Core.Enums;

namespace SupportTicketManagement.Core.DTOs;

public record CreateTicketRequest(
    string Title,
    string Description,
    TicketPriority Priority,
    int CreatedById,
    int? AssignedToId);
