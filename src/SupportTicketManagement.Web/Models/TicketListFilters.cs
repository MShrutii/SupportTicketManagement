namespace SupportTicketManagement.Web.Models;

public class TicketListFilters
{
    public string? Search { get; init; }
    public IReadOnlyList<TicketStatus>? Statuses { get; init; }
    public IReadOnlyList<TicketPriority>? Priorities { get; init; }
    public IReadOnlyList<int>? AssignedToIds { get; init; }
    public IReadOnlyList<int>? CreatedByIds { get; init; }
}
