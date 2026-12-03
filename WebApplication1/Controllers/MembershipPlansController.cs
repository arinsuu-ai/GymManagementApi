// Controllers/MembershipPlansController.cs
using GymManagementSystem.DTOs;
using GymManagementSystem.Exceptions;
using GymManagementSystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers;

[ApiController]
[Route("api/membership-plans")]
public class MembershipPlansController : ControllerBase
{
    private readonly IMembershipPlanService _service;

    public MembershipPlansController(IMembershipPlanService service)
    {
        _service = service;
    }

    /// <summary>API-P1: Create a membership plan</summary>
    [HttpPost]
    [ProducesResponseType(typeof(MembershipPlanResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreateMembershipPlanDto dto)
    {
        try
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (PlanValidationException ex) { return BadRequest(new { message = ex.Message }); }
        catch (PlanConflictException ex) { return Conflict(new { message = ex.Message }); }
    }

    /// <summary>API-P2: Retrieve all membership plans</summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<MembershipPlanResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

    /// <summary>API-P3: Retrieve a membership plan by ID</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(MembershipPlanResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        try { return Ok(await _service.GetByIdAsync(id)); }
        catch (PlanNotFoundException ex) { return NotFound(new { message = ex.Message }); }
    }

    /// <summary>API-P4: Update a membership plan</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(MembershipPlanResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateMembershipPlanDto dto)
    {
        try { return Ok(await _service.UpdateAsync(id, dto)); }
        catch (PlanValidationException ex) { return BadRequest(new { message = ex.Message }); }
        catch (PlanNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (PlanConflictException ex) { return Conflict(new { message = ex.Message }); }
    }

    /// <summary>API-P5: Delete a membership plan</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
        catch (PlanNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (PlanConflictException ex) { return Conflict(new { message = ex.Message }); }
    }
}