using SupportTicketManagement.Core.Enums;

namespace SupportTicketManagement.Core.DTOs;

public record UserResponse(
    int Id,
    string Name,
    string Email,
    UserRole Role);
