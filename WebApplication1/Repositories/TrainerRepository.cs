// Repositories/TrainerRepository.cs
using GymManagementSystem.Data;
using GymManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Repositories;

public class TrainerRepository : ITrainerRepository
{
    private readonly GymDbContext _db;

    public TrainerRepository(GymDbContext db)
    {
        _db = db;
    }

    public Task<List<Trainer>> GetAllAsync() =>
        _db.Trainers.AsNoTracking().OrderBy(t => t.Id).ToListAsync();

    public Task<Trainer?> GetByIdAsync(int id) =>
        _db.Trainers.FirstOrDefaultAsync(t => t.Id == id);

    public Task<bool> DuplicateExistsAsync(string name, string phone, int? excludeId = null)
    {
        var lowered = name.ToLower();
        return _db.Trainers.AnyAsync(t =>
            t.Name.ToLower() == lowered &&
            t.Phone == phone &&
            (excludeId == null || t.Id != excludeId));
    }

    public async Task<Trainer> AddAsync(Trainer trainer)
    {
        _db.Trainers.Add(trainer);
        await _db.SaveChangesAsync();
        return trainer;
    }

    public async Task UpdateAsync(Trainer trainer)
    {
        _db.Trainers.Update(trainer);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Trainer trainer)
    {
        _db.Trainers.Remove(trainer);
        await _db.SaveChangesAsync();
    }
}