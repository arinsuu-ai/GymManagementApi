// Repositories/ITrainerRepository.cs
using GymManagementSystem.Models;

namespace GymManagementSystem.Repositories;

public interface ITrainerRepository
{
    Task<List<Trainer>> GetAllAsync();
    Task<Trainer?> GetByIdAsync(int id);
    Task<bool> DuplicateExistsAsync(string name, string phone, int? excludeId = null);
    Task<Trainer> AddAsync(Trainer trainer);
    Task UpdateAsync(Trainer trainer);
    Task DeleteAsync(Trainer trainer);
}