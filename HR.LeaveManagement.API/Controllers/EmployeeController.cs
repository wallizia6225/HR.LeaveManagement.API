using HR.LeaveManagement.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace HR.LeaveManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployeesController : ControllerBase
{
    private readonly IEmployeeService _employeeService;

    public EmployeesController(IEmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var employee = await _employeeService.GetEmployeeByIdAsync(id);

        if (employee == null)
            return NotFound(new { message = $"Employee with ID {id} not found." });

        return Ok(employee);
    }

    [HttpGet("active")]
    public async Task<IActionResult> GetActive()
    {
        var employees = await _employeeService.GetActiveEmployeesAsync();
        return Ok(employees);
    }
}