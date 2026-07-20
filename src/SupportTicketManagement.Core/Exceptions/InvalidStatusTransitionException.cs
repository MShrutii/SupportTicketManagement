using SupportTicketManagement.Core.Enums;

namespace SupportTicketManagement.Core.Exceptions;

public class InvalidStatusTransitionException(TicketStatus from, TicketStatus to)
    : Exception($"Cannot transition ticket status from {from} to {to}.")
{
    public TicketStatus From { get; } = from;
    public TicketStatus To { get; } = to;
}
