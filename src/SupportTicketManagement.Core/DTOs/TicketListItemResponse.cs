using SupportTicketManagement.Core.Enums;

namespace SupportTicketManagement.Core.DTOs;

public record TicketListItemResponse(
    int Id,
    string Title,
    TicketPriority Priority,
    TicketStatus Status,
    string? AssignedToName,
    string CreatedByName,
    DateTime CreatedAt,
    DateTime UpdatedAt);
