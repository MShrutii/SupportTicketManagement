namespace SupportTicketManagement.Core.DTOs;

public record CreateCommentRequest(
    string Message,
    int CreatedById);
