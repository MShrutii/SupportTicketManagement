using Microsoft.AspNetCore.Mvc;
using SupportTicketManagement.Core.DTOs;
using SupportTicketManagement.Core.Enums;
using SupportTicketManagement.Core.Exceptions;
using SupportTicketManagement.Core.Interfaces;

namespace SupportTicketManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketsController(ITicketService ticketService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<TicketListItemResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<TicketListItemResponse>>> List(
        [FromQuery] string? search,
        [FromQuery] TicketStatus[]? statuses,
        [FromQuery] TicketPriority[]? priorities,
        [FromQuery] int[]? assignedToIds,
        [FromQuery] int[]? createdByIds,
        CancellationToken cancellationToken)
    {
        var query = new TicketListQuery(
            search,
            statuses?.Length > 0 ? statuses : null,
            priorities?.Length > 0 ? priorities : null,
            assignedToIds?.Length > 0 ? assignedToIds : null,
            createdByIds?.Length > 0 ? createdByIds : null);

        var tickets = await ticketService.ListAsync(query, cancellationToken);
        return Ok(tickets);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(TicketDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TicketDetailResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        try
        {
            var ticket = await ticketService.GetByIdAsync(id, cancellationToken);
            return Ok(ticket);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new ProblemDetails
            {
                Title = "Ticket not found",
                Detail = ex.Message,
                Status = StatusCodes.Status404NotFound
            });
        }
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(TicketDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TicketDetailResponse>> Update(
        int id,
        [FromBody] UpdateTicketRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var ticket = await ticketService.UpdateAsync(id, request, cancellationToken);
            return Ok(ticket);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new ProblemDetails
            {
                Title = "Resource not found",
                Detail = ex.Message,
                Status = StatusCodes.Status404NotFound
            });
        }
    }

    [HttpPatch("{id:int}/status")]
    [ProducesResponseType(typeof(TicketDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TicketDetailResponse>> ChangeStatus(
        int id,
        [FromBody] ChangeTicketStatusRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var ticket = await ticketService.ChangeStatusAsync(id, request, cancellationToken);
            return Ok(ticket);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new ProblemDetails
            {
                Title = "Resource not found",
                Detail = ex.Message,
                Status = StatusCodes.Status404NotFound
            });
        }
        catch (InvalidStatusTransitionException ex)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Invalid status transition",
                Detail = ex.Message,
                Status = StatusCodes.Status400BadRequest
            });
        }
    }


    [HttpPost("{id:int}/comments")]
    [ProducesResponseType(typeof(TicketDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TicketDetailResponse>> AddComment(
        int id,
        [FromBody] CreateCommentRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var ticket = await ticketService.AddCommentAsync(id, request, cancellationToken);
            return Ok(ticket);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new ProblemDetails
            {
                Title = "Resource not found",
                Detail = ex.Message,
                Status = StatusCodes.Status404NotFound
            });
        }
    }

    [HttpPost]
    [ProducesResponseType(typeof(TicketResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TicketResponse>> Create(
        [FromBody] CreateTicketRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var ticket = await ticketService.CreateAsync(request, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = ticket.Id }, ticket);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new ProblemDetails
            {
                Title = "Resource not found",
                Detail = ex.Message,
                Status = StatusCodes.Status404NotFound
            });
        }
    }
}
