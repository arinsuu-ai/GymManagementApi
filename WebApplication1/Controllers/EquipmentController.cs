// Controllers/EquipmentController.cs
using GymManagementSystem.DTOs;
using GymManagementSystem.Models;
using GymManagementSystem.Services;
using Microsoft.AspNetCore.Mvc;
using GymManagementSystem.Api.DTOs;
using GymManagementSystem.Api.Services;

namespace GymManagementSystem.Controllers;

[ApiController]
[Route("api/[controller]")] // -> /api/equipment
[Produces("application/json")]
public class EquipmentController(IEquipmentService service) : ControllerBase
{
    /// <summary>API-E1: Add new equipment.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(Equipment), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] EquipmentRequest request)
    {
        var result = await service.CreateAsync(request);
        return result.IsSuccess
            ? CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result.Data)
            : Fail(result);
    }

    /// <summary>API-E2: Retrieve all equipment.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<Equipment>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var result = await service.GetAllAsync();
        return Ok(result.Data);
    }

    /// <summary>API-E7: Retrieve equipment due for maintenance (excludes Retired).</summary>
    [HttpGet("maintenance-due")]
    [ProducesResponseType(typeof(List<Equipment>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMaintenanceDue()
    {
        var result = await service.GetDueForMaintenanceAsync();
        return Ok(result.Data);
    }

    /// <summary>API-E3: Retrieve equipment by ID.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Equipment), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await service.GetByIdAsync(id);
        return result.IsSuccess ? Ok(result.Data) : Fail(result);
    }

    /// <summary>API-E4: Update equipment details.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(Equipment), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(int id, [FromBody] EquipmentRequest request)
    {
        var result = await service.UpdateAsync(id, request);
        return result.IsSuccess ? Ok(result.Data) : Fail(result);
    }

    /// <summary>API-E5: Delete equipment.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await service.DeleteAsync(id);
        return result.IsSuccess ? NoContent() : Fail(result);
    }

    /// <summary>API-E6: Update equipment status.</summary>
    [HttpPatch("{id:int}/status")]
    [ProducesResponseType(typeof(Equipment), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateEquipmentStatusRequest request)
    {
        var result = await service.UpdateStatusAsync(id, request.Status);
        return result.IsSuccess ? Ok(result.Data) : Fail(result);
    }

    // Maps a failed service result to the status codes in TRD section 5.3.
    private IActionResult Fail<T>(ServiceResult<T> result)
    {
        var (code, title) = result.Status switch
        {
            ServiceStatus.BadRequest => (StatusCodes.Status400BadRequest, "Bad Request"),
            ServiceStatus.NotFound => (StatusCodes.Status404NotFound, "Not Found"),
            ServiceStatus.Conflict => (StatusCodes.Status409Conflict, "Conflict"),
            _ => (StatusCodes.Status500InternalServerError, "Error")
        };

        return StatusCode(code, new ProblemDetails
        {
            Status = code,
            Title = title,
            Detail = result.Message
        });
    }
}