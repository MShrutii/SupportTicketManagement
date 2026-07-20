using SupportTicketManagement.Core.Enums;

namespace SupportTicketManagement.Core.DTOs;

public record UpdateTicketRequest(
    string Title,
    string Description,
    TicketPriority Priority,
    int? AssignedToId);
