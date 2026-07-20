using SupportTicketManagement.Core.Enums;

namespace SupportTicketManagement.Core.DTOs;

public record ChangeTicketStatusRequest(TicketStatus Status);
