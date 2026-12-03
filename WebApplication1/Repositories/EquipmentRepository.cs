// Repositories/EquipmentRepository.cs
using GymManagementSystem.Data;
using GymManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using GymManagementSystem.Api.Repositories;

namespace GymManagementSystem.Repositories;

public class EquipmentRepository(GymDbContext db) : IEquipmentRepository
{
    public Task<List<Equipment>> GetAllAsync() =>
        db.Equipment.AsNoTracking().OrderBy(e => e.Id).ToListAsync();

    public Task<Equipment?> GetByIdAsync(int id) =>
        db.Equipment.FirstOrDefaultAsync(e => e.Id == id);

    public Task<bool> NameExistsAsync(string name, int? excludeId = null)
    {
        var lowered = name.ToLower();
        return db.Equipment.AnyAsync(e =>
            e.Name.ToLower() == lowered && (excludeId == null || e.Id != excludeId));
    }

    public Task<List<Equipment>> GetDueForMaintenanceAsync(DateTime asOfUtc) =>
        db.Equipment.AsNoTracking()
            .Where(e => e.Status != EquipmentStatus.Retired
                        && e.NextMaintenanceDate != null
                        && e.NextMaintenanceDate <= asOfUtc)
            .OrderBy(e => e.NextMaintenanceDate)
            .ToListAsync();

    public async Task<Equipment> AddAsync(Equipment equipment)
    {
        db.Equipment.Add(equipment);
        await db.SaveChangesAsync();
        return equipment;
    }

    public async Task UpdateAsync(Equipment equipment)
    {
        db.Equipment.Update(equipment);
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Equipment equipment)
    {
        db.Equipment.Remove(equipment);
        await db.SaveChangesAsync();
    }
}