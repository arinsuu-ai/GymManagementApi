// Controllers/MembershipPlansController.cs
using GymManagementSystem.DTOs;
using GymManagementSystem.Exceptions;
using GymManagementSystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers;

// Errors use the same ProblemDetails format as MembersController (400 / 404 / 409).
[ApiController]
[Route("api/membership-plans")]
[Produces("application/json")]
public class MembershipPlansController : ControllerBase
{
    private readonly IMembershipPlanService _service;

    public MembershipPlansController(IMembershipPlanService service)
    {
        _service = service;
    }

    /// <summary>API-P1: Create a membership plan.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(MembershipPlanResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<MembershipPlanResponseDto>> Create([FromBody] CreateMembershipPlanDto dto)
    {
        try
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (PlanValidationException ex) { return Problem(ex.Message, statusCode: StatusCodes.Status400BadRequest, title: "Bad Request"); }
        catch (PlanConflictException ex) { return Problem(ex.Message, statusCode: StatusCodes.Status409Conflict, title: "Conflict"); }
    }

    /// <summary>API-P2: Retrieve all membership plans.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<MembershipPlanResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<MembershipPlanResponseDto>>> GetAll()
    {
        return Ok(await _service.GetAllAsync());
    }

    /// <summary>API-P3: Retrieve a membership plan by ID.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(MembershipPlanResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MembershipPlanResponseDto>> GetById(int id)
    {
        try
        {
            return Ok(await _service.GetByIdAsync(id));
        }
        catch (PlanNotFoundException ex) { return Problem(ex.Message, statusCode: StatusCodes.Status404NotFound, title: "Not Found"); }
    }

    /// <summary>API-P4: Update a membership plan.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(MembershipPlanResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<MembershipPlanResponseDto>> Update(int id, [FromBody] UpdateMembershipPlanDto dto)
    {
        try
        {
            return Ok(await _service.UpdateAsync(id, dto));
        }
        catch (PlanValidationException ex) { return Problem(ex.Message, statusCode: StatusCodes.Status400BadRequest, title: "Bad Request"); }
        catch (PlanNotFoundException ex) { return Problem(ex.Message, statusCode: StatusCodes.Status404NotFound, title: "Not Found"); }
        catch (PlanConflictException ex) { return Problem(ex.Message, statusCode: StatusCodes.Status409Conflict, title: "Conflict"); }
    }

    /// <summary>API-P5: Delete a membership plan (not allowed while assigned to a member).</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
        catch (PlanNotFoundException ex) { return Problem(ex.Message, statusCode: StatusCodes.Status404NotFound, title: "Not Found"); }
        catch (PlanConflictException ex) { return Problem(ex.Message, statusCode: StatusCodes.Status409Conflict, title: "Conflict"); }
    }
}
