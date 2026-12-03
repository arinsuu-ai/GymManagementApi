// Repositories/IEquipmentRepository.cs
using GymManagementSystem.Models;

namespace GymManagementSystem.Repositories;

public interface IEquipmentRepository
{
    Task<List<Equipment>> GetAllAsync();
    Task<Equipment?> GetByIdAsync(int id);
    Task<bool> NameExistsAsync(string name, int? excludeId = null);
    Task<List<Equipment>> GetDueForMaintenanceAsync(DateTime asOfUtc);
    Task<Equipment> AddAsync(Equipment equipment);
    Task UpdateAsync(Equipment equipment);
    Task DeleteAsync(Equipment equipment);
}