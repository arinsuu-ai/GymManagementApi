using System.ComponentModel.DataAnnotations;
using GymManagementSystem.Models;
using GymManagementSystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers;

[ApiController]
[Route("api/attendance")]
[Produces("application/json")]
public class AttendanceController : ControllerBase
{
    private readonly IAttendanceService _service;

    public AttendanceController(IAttendanceService service) => _service = service;

    /// <summary>Check in an eligible member using the server UTC clock.</summary>
    [HttpPost("check-in")]
    [ProducesResponseType(typeof(AttendanceResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AttendanceResponse>> CheckIn([FromBody] AttendanceRequest request)
    {
        try
        {
            var created = await _service.CheckInAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (ForbiddenException ex) { return Problem(ex.Message, statusCode: StatusCodes.Status403Forbidden, title: "Forbidden"); }
        catch (NotFoundException ex) { return Problem(ex.Message, statusCode: StatusCodes.Status404NotFound, title: "Not Found"); }
        catch (ConflictException ex) { return Problem(ex.Message, statusCode: StatusCodes.Status409Conflict, title: "Conflict"); }
    }

    /// <summary>Close the member's active visit, including after membership expiry.</summary>
    [HttpPost("check-out")]
    [ProducesResponseType(typeof(AttendanceResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AttendanceResponse>> CheckOut([FromBody] AttendanceRequest request)
    {
        try
        {
            return Ok(await _service.CheckOutAsync(request));
        }
        catch (NotFoundException ex) { return Problem(ex.Message, statusCode: StatusCodes.Status404NotFound, title: "Not Found"); }
        catch (ConflictException ex) { return Problem(ex.Message, statusCode: StatusCodes.Status409Conflict, title: "Conflict"); }
    }

    /// <summary>Retrieve attendance, newest check-in first.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<AttendanceResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<AttendanceResponse>>> GetAll() =>
        Ok(await _service.GetAllAsync());

    /// <summary>Retrieve an attendance record by ID.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(AttendanceResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AttendanceResponse>> GetById([Range(1, int.MaxValue)] int id)
    {
        try
        {
            return Ok(await _service.GetByIdAsync(id));
        }
        catch (NotFoundException ex) { return Problem(ex.Message, statusCode: StatusCodes.Status404NotFound, title: "Not Found"); }
    }

    /// <summary>Retrieve a registered member's attendance history, newest check-in first.</summary>
    [HttpGet("member/{memberId}")]
    [ProducesResponseType(typeof(List<AttendanceResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<AttendanceResponse>>> History([Range(1, int.MaxValue)] int memberId)
    {
        try
        {
            return Ok(await _service.HistoryAsync(memberId));
        }
        catch (NotFoundException ex) { return Problem(ex.Message, statusCode: StatusCodes.Status404NotFound, title: "Not Found"); }
    }

    /// <summary>Retrieve everyone currently inside, including visits opened before midnight.</summary>
    [HttpGet("today")]
    [ProducesResponseType(typeof(List<AttendanceResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<AttendanceResponse>>> Today() =>
        Ok(await _service.TodayAsync());
}
