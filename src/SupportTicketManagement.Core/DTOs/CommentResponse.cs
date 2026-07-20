namespace SupportTicketManagement.Core.DTOs;

public record CommentResponse(
    int Id,
    string Message,
    string CreatedByName,
    DateTime CreatedAt);
