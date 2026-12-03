using GymManagementSystem.Models;
using GymManagementSystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers;

[ApiController]
[Route("api/members")]
[Produces("application/json")]
public class MembersController : ControllerBase
{
    private readonly IMemberService _service;

    public MembersController(IMemberService service) => _service = service;

    /// <summary>API-M1: Register a new member.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(MemberResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<MemberResponse>> Create([FromBody] MemberRequest request)
    {
        try
        {
            var created = await _service.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (NotFoundException ex) { return Problem(ex.Message, statusCode: StatusCodes.Status404NotFound, title: "Not Found"); }
        catch (ConflictException ex) { return Problem(ex.Message, statusCode: StatusCodes.Status409Conflict, title: "Conflict"); }
    }

    /// <summary>API-M2: Retrieve all members.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<MemberResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<MemberResponse>>> GetAll()
    {
        return Ok(await _service.GetAllAsync());
    }

    /// <summary>API-M3: Retrieve a member by ID.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(MemberResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MemberResponse>> GetById(int id)
    {
        try
        {
            return Ok(await _service.GetByIdAsync(id));
        }
        catch (NotFoundException ex) { return Problem(ex.Message, statusCode: StatusCodes.Status404NotFound, title: "Not Found"); }
    }

    /// <summary>API-M4: Update member information.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(MemberResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<MemberResponse>> Update(int id, [FromBody] MemberRequest request)
    {
        try
        {
            return Ok(await _service.UpdateAsync(id, request));
        }
        catch (NotFoundException ex) { return Problem(ex.Message, statusCode: StatusCodes.Status404NotFound, title: "Not Found"); }
        catch (ConflictException ex) { return Problem(ex.Message, statusCode: StatusCodes.Status409Conflict, title: "Conflict"); }
    }

    /// <summary>API-M5: Delete a member record (not allowed while the membership is active).</summary>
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
        catch (NotFoundException ex) { return Problem(ex.Message, statusCode: StatusCodes.Status404NotFound, title: "Not Found"); }
        catch (ConflictException ex) { return Problem(ex.Message, statusCode: StatusCodes.Status409Conflict, title: "Conflict"); }
    }
}
