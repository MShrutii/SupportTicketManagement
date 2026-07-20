using SupportTicketManagement.Core.Enums;

namespace SupportTicketManagement.Core.DTOs;

public record TicketResponse(
    int Id,
    string Title,
    string Description,
    TicketPriority Priority,
    TicketStatus Status,
    int? AssignedToId,
    string? AssignedToName,
    int CreatedById,
    string CreatedByName,
    DateTime CreatedAt,
    DateTime UpdatedAt);
