using SupportTicketManagement.Core.Enums;
using SupportTicketManagement.Core.Services;

namespace SupportTicketManagement.Tests;

public class TicketStatusStateMachineTests
{
    [Theory]
    [InlineData(TicketStatus.New, TicketStatus.Open, true)]
    [InlineData(TicketStatus.New, TicketStatus.Closed, true)]
    [InlineData(TicketStatus.New, TicketStatus.Resolved, false)]
    [InlineData(TicketStatus.Open, TicketStatus.InProgress, true)]
    [InlineData(TicketStatus.Closed, TicketStatus.Open, true)]
    [InlineData(TicketStatus.Closed, TicketStatus.Closed, false)]
    public void CanTransition_ReturnsExpectedResult(TicketStatus from, TicketStatus to, bool expected)
    {
        var result = TicketStatusStateMachine.CanTransition(from, to);
        Assert.Equal(expected, result);
    }
}
