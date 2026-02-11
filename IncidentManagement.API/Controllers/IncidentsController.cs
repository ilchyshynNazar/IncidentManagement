using IncidentManagement.Application.Abstractions;
using IncidentManagement.Application.DTOs.Requests;
using IncidentManagement.Application.DTOs.Responses;
using Microsoft.AspNetCore.Mvc;

namespace IncidentManagement.API.Controllers;

[ApiController]
[Route("api/incidents")]
public class IncidentsController : ControllerBase
{
    private readonly IIncidentService _incidentService;

    public IncidentsController(IIncidentService incidentService)
    {
        _incidentService = incidentService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateIncident([FromBody] CreateIncidentRequest request)
    {
        var result = await _incidentService.CreateIncidentAsync(request);
        return StatusCode(StatusCodes.Status201Created, result);
    }
}

