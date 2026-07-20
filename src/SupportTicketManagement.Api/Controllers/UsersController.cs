using Microsoft.AspNetCore.Mvc;
using SupportTicketManagement.Core.DTOs;
using SupportTicketManagement.Core.Interfaces;

namespace SupportTicketManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController(IUserRepository userRepository) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<UserResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<UserResponse>>> GetAll(CancellationToken cancellationToken)
    {
        var users = await userRepository.GetAllAsync(cancellationToken);
        var response = users
            .Select(u => new UserResponse(u.Id, u.Name, u.Email, u.Role))
            .ToList();

        return Ok(response);
    }
}
