using SupportTicketManagement.Core.Enums;

namespace SupportTicketManagement.Core.DTOs;

public record TicketListQuery(
    string? Search = null,
    IReadOnlyList<TicketStatus>? Statuses = null,
    IReadOnlyList<TicketPriority>? Priorities = null,
    IReadOnlyList<int>? AssignedToIds = null,
    IReadOnlyList<int>? CreatedByIds = null);
