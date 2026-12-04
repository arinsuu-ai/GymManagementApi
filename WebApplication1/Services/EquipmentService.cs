// Services/EquipmentService.cs
using System.Text.RegularExpressions;
using GymManagementSystem.DTOs;
using GymManagementSystem.Models;
using GymManagementSystem.Repositories;

namespace GymManagementSystem.Services;

public class EquipmentService(IEquipmentRepository repository) : IEquipmentService
{
    // Letters, numbers and spaces only (no special characters).
    private static readonly Regex NamePattern = new(@"^[\p{L}\p{N} ]+$", RegexOptions.Compiled);

    public async Task<ServiceResult<List<Equipment>>> GetAllAsync() =>
        ServiceResult<List<Equipment>>.Ok(await repository.GetAllAsync());

    public async Task<ServiceResult<Equipment>> GetByIdAsync(int id)
    {
        var equipment = await repository.GetByIdAsync(id);
        return equipment is null
            ? ServiceResult<Equipment>.NotFound("Equipment not found.")
            : ServiceResult<Equipment>.Ok(equipment);
    }

    public async Task<ServiceResult<Equipment>> CreateAsync(EquipmentRequest request)
    {
        var name = request.Name.Trim();
        if (name.Length == 0)
            return ServiceResult<Equipment>.BadRequest("Name is required.");

        var nameError = ValidateName(name);
        if (nameError is not null)
            return ServiceResult<Equipment>.BadRequest(nameError);

        if (request.Quantity is null)
            return ServiceResult<Equipment>.BadRequest("Quantity is required.");
        if (request.Quantity <= 0)
            return ServiceResult<Equipment>.BadRequest("Quantity must be greater than 0.");

        var status = EquipmentStatus.Available;
        if (!string.IsNullOrWhiteSpace(request.Status)
            && !EquipmentStatus.TryNormalize(request.Status, out status))
            return ServiceResult<Equipment>.BadRequest("Invalid status value.");

        if (await repository.NameExistsAsync(name))
            return ServiceResult<Equipment>.Conflict("Equipment name already exists.");

        var created = await repository.AddAsync(new Equipment
        {
            Name = name,
            Quantity = request.Quantity.Value,
            Status = status,
            NextMaintenanceDate = ToUtc(request.NextMaintenanceDate)
        });
        return ServiceResult<Equipment>.Ok(created);
    }

    public async Task<ServiceResult<Equipment>> UpdateAsync(int id, EquipmentRequest request)
    {
        var name = request.Name.Trim();
        if (name.Length == 0)
            return ServiceResult<Equipment>.BadRequest("Invalid equipment information.");

        var nameError = ValidateName(name);
        if (nameError is not null)
            return ServiceResult<Equipment>.BadRequest(nameError);

        if (request.Quantity is null or <= 0)
            return ServiceResult<Equipment>.BadRequest("Quantity must be greater than 0.");

        string? newStatus = null;
        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            if (!EquipmentStatus.TryNormalize(request.Status, out var parsed))
                return ServiceResult<Equipment>.BadRequest("Invalid status value.");
            newStatus = parsed;
        }

        var equipment = await repository.GetByIdAsync(id);
        if (equipment is null)
            return ServiceResult<Equipment>.NotFound("Equipment not found.");

        if (newStatus == EquipmentStatus.Available && equipment.Status == EquipmentStatus.Retired)
            return ServiceResult<Equipment>.Conflict("Invalid equipment status transition.");

        if (await repository.NameExistsAsync(name, excludeId: id))
            return ServiceResult<Equipment>.Conflict("Equipment name already exists.");

        equipment.Name = name;
        equipment.Quantity = request.Quantity.Value;
        equipment.Status = newStatus ?? equipment.Status;
        equipment.NextMaintenanceDate = ToUtc(request.NextMaintenanceDate);

        await repository.UpdateAsync(equipment);
        return ServiceResult<Equipment>.Ok(equipment);
    }

    public async Task<ServiceResult<bool>> DeleteAsync(int id)
    {
        var equipment = await repository.GetByIdAsync(id);
        if (equipment is null)
            return ServiceResult<bool>.NotFound("Equipment not found.");

        if (equipment.Status == EquipmentStatus.UnderMaintenance)
            return ServiceResult<bool>.Conflict("Cannot delete equipment under maintenance.");

        await repository.DeleteAsync(equipment);
        return ServiceResult<bool>.Ok(true);
    }

    public async Task<ServiceResult<Equipment>> UpdateStatusAsync(int id, string? status)
    {
        if (!EquipmentStatus.TryNormalize(status, out var newStatus))
            return ServiceResult<Equipment>.BadRequest("Invalid status value.");

        var equipment = await repository.GetByIdAsync(id);
        if (equipment is null)
            return ServiceResult<Equipment>.NotFound("Equipment not found.");

        if (equipment.Status == EquipmentStatus.Retired && newStatus == EquipmentStatus.Available)
            return ServiceResult<Equipment>.Conflict("Invalid equipment status transition.");

        equipment.Status = newStatus;
        await repository.UpdateAsync(equipment);
        return ServiceResult<Equipment>.Ok(equipment);
    }

    public async Task<ServiceResult<List<Equipment>>> GetDueForMaintenanceAsync() =>
        ServiceResult<List<Equipment>>.Ok(await repository.GetDueForMaintenanceAsync(DateTime.UtcNow));

    // Returns an error message, or null when the name is fine.
    private static string? ValidateName(string name)
    {
        if (name.Length > 100)
            return "Name must not exceed 100 characters.";
        if (!NamePattern.IsMatch(name))
            return "Name must not contain special characters.";
        return null;
    }

    // Npgsql (timestamptz) only accepts UTC DateTimes.
    private static DateTime? ToUtc(DateTime? value) => value switch
    {
        null => null,
        { Kind: DateTimeKind.Utc } v => v,
        { Kind: DateTimeKind.Local } v => v.ToUniversalTime(),
        var v => DateTime.SpecifyKind(v.Value, DateTimeKind.Utc)
    };
}