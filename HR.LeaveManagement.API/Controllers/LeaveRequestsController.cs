using HR.LeaveManagement.API.Dtos;
using HR.LeaveManagement.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace HR.LeaveManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LeaveRequestsController : ControllerBase
{
    private readonly ILeaveService _leaveService;
    private readonly ILogger<LeaveRequestsController> _logger;

    public LeaveRequestsController(ILeaveService leaveService, ILogger<LeaveRequestsController> logger)
    {
        _leaveService = leaveService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<LeaveRequestResponseDto>>> GetRequests(
        [FromQuery] int? employeeId,
        [FromQuery] string? status,
        [FromQuery] int? leaveTypeId,
        [FromQuery] DateTime? fromDate,
        [FromQuery] DateTime? toDate)
    {
        try
        {
            var filter = new LeaveRequestFilterDto
            {
                EmployeeId = employeeId,
                Status = status,
                LeaveTypeId = leaveTypeId,
                FromDate = fromDate,
                ToDate = toDate
            };

            var requests = await _leaveService.GetLeaveRequestsAsync(filter);
            return Ok(requests);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching leave requests");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<LeaveRequestResponseDto>> GetRequest(int id)
    {
        try
        {
            var request = await _leaveService.GetLeaveRequestByIdAsync(id);
            if (request == null) return NotFound();
            return Ok(request);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching leave request {Id}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPost]
    public async Task<ActionResult<LeaveRequestResponseDto>> CreateRequest([FromBody] CreateLeaveRequestDto dto)
    {
        try
        {
            var result = await _leaveService.CreateLeaveRequestAsync(dto);
            return CreatedAtAction(nameof(GetRequest), new { id = result.Id }, result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating leave request");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPost("{id}/process")]
    public async Task<ActionResult<LeaveRequestResponseDto>> ProcessRequest(
        int id,
        [FromBody] ProcessLeaveRequestDto dto,
        [FromQuery] int processorId = 1) // In real app, get from auth token
    {
        try
        {
            var result = await _leaveService.ProcessLeaveRequestAsync(id, dto, processorId);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing leave request {Id}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPost("{id}/cancel")]
    public async Task<IActionResult> CancelRequest(int id)
    {
        try
        {
            await _leaveService.CancelLeaveRequestAsync(id);
            return Ok(new { message = "Request cancelled successfully." });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error cancelling leave request {Id}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("check-overlap")]
    public async Task<ActionResult<bool>> CheckOverlap(
        [FromQuery] int employeeId,
        [FromQuery] DateTime startDate,
        [FromQuery] DateTime endDate)
    {
        var hasOverlap = await _leaveService.HasOverlappingRequestsAsync(employeeId, startDate, endDate);
        return Ok(new { hasOverlap });
    }
}