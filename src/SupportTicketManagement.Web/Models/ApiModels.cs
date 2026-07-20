namespace SupportTicketManagement.Web.Models;

public enum TicketPriority
{
    Low = 1,
    Medium = 2,
    High = 3,
    Critical = 4
}

public enum TicketStatus
{
    New = 1,
    Open = 2,
    InProgress = 3,
    Resolved = 4,
    Closed = 5
}

public enum UserRole
{
    Admin = 1,
    Agent = 2,
    User = 3
}

public record CreateTicketRequest(
    string Title,
    string Description,
    TicketPriority Priority,
    int CreatedById,
    int? AssignedToId);

public record UpdateTicketRequest(
    string Title,
    string Description,
    TicketPriority Priority,
    int? AssignedToId);

public record ChangeTicketStatusRequest(TicketStatus Status);

public record CreateCommentRequest(
    string Message,
    int CreatedById);

public record TicketListItemResponse(
    int Id,
    string Title,
    TicketPriority Priority,
    TicketStatus Status,
    string? AssignedToName,
    string CreatedByName,
    DateTime CreatedAt,
    DateTime UpdatedAt);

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

public record CommentResponse(
    int Id,
    string Message,
    string CreatedByName,
    DateTime CreatedAt);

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

public record UserResponse(
    int Id,
    string Name,
    string Email,
    UserRole Role);

public class ApiErrorResponse
{
    public string? Title { get; set; }
    public string? Detail { get; set; }
    public int? Status { get; set; }
    public Dictionary<string, string[]>? Errors { get; set; }
}
