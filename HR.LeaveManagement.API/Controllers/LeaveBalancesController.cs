using HR.LeaveManagement.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace HR.LeaveManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LeaveBalancesController : ControllerBase
{
    private readonly ILeaveService _leaveService;

    public LeaveBalancesController(ILeaveService leaveService)
    {
        _leaveService = leaveService;
    }

    [HttpGet("employee/{employeeId}")]
    public async Task<IActionResult> GetBalances(int employeeId)
    {
        var balances = await _leaveService.GetEmployeeBalancesAsync(employeeId);
        return Ok(balances);
    }

    [HttpPost("employee/{employeeId}/recalculate")]
    public async Task<IActionResult> RecalculateAccrued(int employeeId)
    {
        await _leaveService.CalculateAccruedLeavesAsync(employeeId);
        return Ok(new { message = "Accrued leaves recalculated successfully." });
    }
}