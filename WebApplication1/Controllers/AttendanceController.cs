    using GymManagementSystem.Models;
    using GymManagementSystem.Services;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;
    using System.ComponentModel.DataAnnotations;

    namespace GymManagementSystem.Controllers;

    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class AttendanceController : ControllerBase
    {
        private readonly IAttendanceService _service;

        public AttendanceController(IAttendanceService service) => _service = service;

        /// <summary>Check in an eligible member using the server UTC clock.</summary>
        [HttpPost("check-in")]
        [ProducesResponseType(typeof(AttendanceResponse), StatusCodes.Status201Created, Description = "Member checked in. The response includes the new attendance record and its CheckInTime.")]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, Description = "Member ID is required and must be a positive number.")]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden, Description = "The membership is not currently valid for check-in.")]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, Description = "No member matches the supplied ID.")]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict, Description = "The member already has an open attendance record.")]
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
        [ProducesResponseType(typeof(AttendanceResponse), StatusCodes.Status200OK, Description = "Visit closed successfully. The response includes the recorded CheckOutTime.")]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, Description = "Member ID is required and must be a positive number.")]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, Description = "No member matches the supplied ID.")]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict, Description = "The member has no open visit, or the check-out time is not later than check-in.")]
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
        [ProducesResponseType(typeof(List<AttendanceResponse>), StatusCodes.Status200OK, Description = "Returns all attendance records, newest check-in first. The list is empty when no records exist.")]
        public async Task<ActionResult<List<AttendanceResponse>>> GetAll() =>
            Ok(await _service.GetAllAsync());

        /// <summary>Retrieve an attendance record by ID.</summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(AttendanceResponse), StatusCodes.Status200OK, Description = "Returns the attendance record matching the supplied ID.")]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, Description = "The attendance ID must be a positive number.")]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, Description = "No attendance record matches the supplied ID.")]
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
        [ProducesResponseType(typeof(List<AttendanceResponse>), StatusCodes.Status200OK, Description = "Returns this member's attendance history, newest check-in first. The list is empty if no visits are recorded.")]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, Description = "Member ID must be a positive number.")]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, Description = "No member matches the supplied ID.")]
        public async Task<ActionResult<List<AttendanceResponse>>> History([Range(1, int.MaxValue)] int memberId)
        {
            try
            {
                return Ok(await _service.HistoryAsync(memberId));
            }
            catch (NotFoundException ex) { return Problem(ex.Message, statusCode: StatusCodes.Status404NotFound, title: "Not Found"); }
        }

              // Npgsql (timestamptz) only accepts UTC DateTimes.
        private static DateTime ToUtc(DateTime value) => value.Kind switch
        {
            DateTimeKind.Utc => value,
            DateTimeKind.Local => value.ToUniversalTime(),
            _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
        };




        /// <summary>Retrieve everyone currently inside, including visits opened before midnight.</summary>
        [HttpGet("today")]
        [ProducesResponseType(typeof(List<AttendanceResponse>), StatusCodes.Status200OK, Description = "Returns members with an open visit, including visits that began before today. The list is empty when nobody is checked in.")]
        public async Task<ActionResult<List<AttendanceResponse>>> Today() =>
            Ok(await _service.TodayAsync());

    /// <summary>Create an attendance record manually.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(AttendanceResponse), StatusCodes.Status201Created, Description = "Attendance record created with the supplied CheckInTime. CheckOutTime is null until the visit is closed.")]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, Description = "Member ID must be positive. CheckInTime is required and cannot be in the future.")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden, Description = "The member's membership is not currently valid for attendance.")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, Description = "No member matches the supplied ID.")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict, Description = "The member already has an open attendance record.")]
    public async Task<ActionResult<AttendanceResponse>> Create(
        [FromBody] AttendanceCreateRequest request)
    {
        try
        {
            var created = await _service.CreateAsync(request);

            return CreatedAtAction(
                nameof(GetById),
                new { id = created.Id },
                created);
        }
        catch (InvalidAttendanceException ex)
        {
            ModelState.AddModelError(nameof(request.CheckInTime), ex.Message);
            return ValidationProblem(ModelState);
        }
        catch (ForbiddenException ex)
        {
            return Problem(ex.Message, statusCode: 403, title: "Forbidden");
        }
        catch (NotFoundException ex)
        {
            return Problem(ex.Message, statusCode: 404, title: "Not Found");
        }
        catch (ConflictException ex)
        {
            return Problem(ex.Message, statusCode: 409, title: "Conflict");
        }
    }

    /// <summary>Update an existing attendance record.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(AttendanceResponse), StatusCodes.Status200OK, Description = "Attendance times updated. The response includes CheckInTime and CheckOutTime.")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest, Description = "Check-out time is required and must be later than check-in at microsecond precision.")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, Description = "No attendance record matches the supplied ID.")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict, Description = "The attendance record is already closed or no active check-in can be updated.")]
    public async Task<ActionResult<AttendanceResponse>> Update(
        int id,
        [FromBody] AttendanceUpdateRequest request)
    {
        try
        {
            return Ok(await _service.UpdateAsync(id, request));
        }
        catch (InvalidAttendanceException ex)
        {
            return Problem(ex.Message, statusCode: 400, title: "Invalid Attendance");
        }
        catch (NotFoundException ex)
        {
            return Problem(ex.Message, statusCode: 404, title: "Not Found");
        }
        catch (ConflictException ex)
        {
            return Problem(ex.Message, statusCode: 409, title: "Conflict");
        }
    }







}
