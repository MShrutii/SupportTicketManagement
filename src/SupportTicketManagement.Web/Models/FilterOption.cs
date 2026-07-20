namespace SupportTicketManagement.Web.Models;

public sealed class FilterOption<TValue>
{
    public required TValue Value { get; init; }
    public required string Label { get; init; }
}
