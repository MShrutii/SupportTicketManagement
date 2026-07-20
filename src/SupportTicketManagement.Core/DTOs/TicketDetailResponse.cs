using SupportTicketManagement.Core.Enums;

namespace SupportTicketManagement.Core.DTOs;

public record TicketDetailResponse(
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
    DateTime UpdatedAt,
    IReadOnlyList<CommentResponse> Comments,
    IReadOnlyList<TicketStatus> AllowedStatusTransitions);
