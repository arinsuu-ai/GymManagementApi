using GymManagementSystem.Api.DTOs;
using GymManagementSystem.Models;
using GymManagementSystem.Api.Repositories;

namespace GymManagementSystem.Api.Services;

public class EquipmentService(IEquipmentRepository repository) : IEquipmentService
{
    public async Task<ServiceResult<List<Equipment>>> GetAllAsync() =>
        ServiceResult<List<Equipment>>.Ok(await repository.GetAllAsync());

    public async Task<ServiceResult<Equipment>> GetByIdAsync(int id)
    {
        var equipment = await repository.GetByIdAsync(id);
        return equipment is null
            ? ServiceResult<Equipment>.NotFound("Equipment not found.")
            : ServiceResult<Equipment>.Ok(equipment);
    }

    // FR-10, FR-16, FR-17
    public async Task<ServiceResult<Equipment>> CreateAsync(EquipmentRequest request)
    {
        var name = request.Name.Trim();
        if (name.Length == 0)
            return ServiceResult<Equipment>.BadRequest("Name is required.");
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
            Quantity = request.Quantity,
            Status = status,
            NextMaintenanceDate = ToUtc(request.NextMaintenanceDate)
        });
        return ServiceResult<Equipment>.Ok(created);
    }

    // FR-13, FR-19
    public async Task<ServiceResult<Equipment>> UpdateAsync(int id, EquipmentRequest request)
    {
        var name = request.Name.Trim();
        if (name.Length == 0)
            return ServiceResult<Equipment>.BadRequest("Name is required.");
        if (request.Quantity <= 0)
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

        // Retired equipment cannot be set back to Available (also applies via PUT).
        if (newStatus == EquipmentStatus.Available && equipment.Status == EquipmentStatus.Retired)
            return ServiceResult<Equipment>.Conflict("Retired equipment cannot be set back to Available.");

        if (await repository.NameExistsAsync(name, excludeId: id))
            return ServiceResult<Equipment>.Conflict("Equipment name already exists.");

        equipment.Name = name;
        equipment.Quantity = request.Quantity;
        equipment.Status = newStatus ?? equipment.Status;
        equipment.NextMaintenanceDate = ToUtc(request.NextMaintenanceDate);

        await repository.UpdateAsync(equipment);
        return ServiceResult<Equipment>.Ok(equipment);
    }

    // FR-14, FR-19
    public async Task<ServiceResult<bool>> DeleteAsync(int id)
    {
        var equipment = await repository.GetByIdAsync(id);
        if (equipment is null)
            return ServiceResult<bool>.NotFound("Equipment not found.");

        if (equipment.Status == EquipmentStatus.UnderMaintenance)
            return ServiceResult<bool>.Conflict("Equipment under maintenance cannot be deleted.");

        await repository.DeleteAsync(equipment);
        return ServiceResult<bool>.Ok(true);
    }

    // FR-15, FR-16, FR-19
    public async Task<ServiceResult<Equipment>> UpdateStatusAsync(int id, string? status)
    {
        if (!EquipmentStatus.TryNormalize(status, out var newStatus))
            return ServiceResult<Equipment>.BadRequest("Invalid status value.");

        var equipment = await repository.GetByIdAsync(id);
        if (equipment is null)
            return ServiceResult<Equipment>.NotFound("Equipment not found.");

        if (equipment.Status == EquipmentStatus.Retired && newStatus == EquipmentStatus.Available)
            return ServiceResult<Equipment>.Conflict("Retired equipment cannot be set back to Available.");

        equipment.Status = newStatus;
        await repository.UpdateAsync(equipment);
        return ServiceResult<Equipment>.Ok(equipment);
    }

    // FR-18: due or overdue, excluding Retired
    public async Task<ServiceResult<List<Equipment>>> GetDueForMaintenanceAsync() =>
        ServiceResult<List<Equipment>>.Ok(await repository.GetDueForMaintenanceAsync(DateTime.UtcNow));

    // Npgsql (timestamptz) only accepts UTC DateTimes.
    private static DateTime? ToUtc(DateTime? value) => value switch
    {
        null => null,
        { Kind: DateTimeKind.Utc } v => v,
        { Kind: DateTimeKind.Local } v => v.ToUniversalTime(),
        var v => DateTime.SpecifyKind(v.Value, DateTimeKind.Utc)
    };
}
