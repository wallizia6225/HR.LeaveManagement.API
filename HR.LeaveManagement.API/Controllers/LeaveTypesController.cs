using HR.LeaveManagement.API.Data;
using HR.LeaveManagement.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HR.LeaveManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LeaveTypesController : ControllerBase
{
    private readonly LeaveManagementDbContext _context;

    public LeaveTypesController(LeaveManagementDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var types = await _context.LeaveTypes.Where(t => t.IsActive).ToListAsync();
        return Ok(types);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var type = await _context.LeaveTypes.FindAsync(id);
        if (type == null) return NotFound();
        return Ok(type);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] LeaveType leaveType)
    {
        _context.LeaveTypes.Add(leaveType);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = leaveType.Id }, leaveType);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] LeaveType leaveType)
    {
        if (id != leaveType.Id) return BadRequest();

        _context.Entry(leaveType).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var type = await _context.LeaveTypes.FindAsync(id);
        if (type == null) return NotFound();

        type.IsActive = false; // Soft delete
        await _context.SaveChangesAsync();
        return NoContent();
    }
}