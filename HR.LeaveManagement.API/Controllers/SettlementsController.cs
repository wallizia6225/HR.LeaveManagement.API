using HR.LeaveManagement.API.Dtos;
using HR.LeaveManagement.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace HR.LeaveManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SettlementsController : ControllerBase
{
    private readonly ILeaveService _leaveService;

    public SettlementsController(ILeaveService leaveService)
    {
        _leaveService = leaveService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? employeeId)
    {
        var settlements = await _leaveService.GetSettlementsAsync(employeeId);
        return Ok(settlements);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateSettlementDto dto)
    {
        try
        {
            var result = await _leaveService.CreateSettlementAsync(dto);
            return CreatedAtAction(nameof(GetAll), new { id = result.Id }, result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }
}