using SupportTicketManagement.Core.Enums;

namespace SupportTicketManagement.Core.Services;

public static class TicketStatusStateMachine
{
    private static readonly Dictionary<TicketStatus, HashSet<TicketStatus>> AllowedTransitions = new()
    {
        [TicketStatus.New] = [TicketStatus.Open, TicketStatus.Closed],
        [TicketStatus.Open] = [TicketStatus.InProgress, TicketStatus.Resolved, TicketStatus.Closed],
        [TicketStatus.InProgress] = [TicketStatus.Resolved, TicketStatus.Open, TicketStatus.Closed],
        [TicketStatus.Resolved] = [TicketStatus.Closed, TicketStatus.Open],
        [TicketStatus.Closed] = [TicketStatus.Open]
    };

    public static bool CanTransition(TicketStatus from, TicketStatus to) =>
        from != to && AllowedTransitions.TryGetValue(from, out var targets) && targets.Contains(to);

    public static IReadOnlyCollection<TicketStatus> GetAllowedTransitions(TicketStatus from) =>
        AllowedTransitions.TryGetValue(from, out var targets)
            ? targets
            : Array.Empty<TicketStatus>();
}
