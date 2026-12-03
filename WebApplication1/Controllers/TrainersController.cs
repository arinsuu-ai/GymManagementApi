// Controllers/TrainersController.cs
using GymManagementSystem.DTOs;
using GymManagementSystem.Exceptions;
using GymManagementSystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers;

[ApiController]
[Route("api/trainers")]
public class TrainersController : ControllerBase
{
    private readonly ITrainerService _service;

    public TrainersController(ITrainerService service)
    {
        _service = service;
    }

    /// <summary>API-T1: Create a trainer</summary>
    [HttpPost]
    [ProducesResponseType(typeof(TrainerResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] TrainerRequest request)
    {
        try
        {
            var created = await _service.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (TrainerConflictException ex) { return Conflict(new { message = ex.Message }); }
    }

    /// <summary>API-T2: Retrieve all trainers</summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<TrainerResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

    /// <summary>API-T3: Retrieve a trainer by ID</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(TrainerResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        try { return Ok(await _service.GetByIdAsync(id)); }
        catch (TrainerNotFoundException ex) { return NotFound(new { message = ex.Message }); }
    }

    /// <summary>API-T4: Update a trainer</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(TrainerResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(int id, [FromBody] TrainerRequest request)
    {
        try { return Ok(await _service.UpdateAsync(id, request)); }
        catch (TrainerNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (TrainerConflictException ex) { return Conflict(new { message = ex.Message }); }
    }

    /// <summary>API-T5: Delete a trainer</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
        catch (TrainerNotFoundException ex) { return NotFound(new { message = ex.Message }); }
    }
}