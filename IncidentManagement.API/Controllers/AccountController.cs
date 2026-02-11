using IncidentManagement.Application.Abstractions;
using IncidentManagement.Contracts.Requests;
using Microsoft.AspNetCore.Mvc;

namespace IncidentManagement.API.Controllers;

[ApiController]
[Route("api/accounts")]
public class AccountController : ControllerBase
{
    private readonly IAccountService _accountService;

    public AccountController(IAccountService accountService)
    {
        _accountService = accountService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateAccount([FromBody] CreateAccountRequest request)
    {
        await _accountService.CreateAccountAsync(request);
        return StatusCode(StatusCodes.Status201Created);
    }
}
