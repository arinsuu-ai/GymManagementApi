// Repositories/MembershipPlanRepository.cs
using GymManagementSystem.Data;
using GymManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Repositories;

public class MembershipPlanRepository : IMembershipPlanRepository
{
    private readonly GymDbContext _db;

    public MembershipPlanRepository(GymDbContext db)
    {
        _db = db;
    }

    public Task<List<MembershipPlan>> GetAllAsync() =>
        _db.MembershipPlans.AsNoTracking().OrderBy(p => p.Id).ToListAsync();

    public Task<MembershipPlan?> GetByIdAsync(int id) =>
        _db.MembershipPlans.FirstOrDefaultAsync(p => p.Id == id);

    public Task<bool> NameExistsAsync(string name, int? excludeId = null)
    {
        var lowered = name.ToLower();
        return _db.MembershipPlans.AnyAsync(p =>
            p.Name.ToLower() == lowered && (excludeId == null || p.Id != excludeId));
    }

    public Task<bool> IsAssignedToMemberAsync(int id) =>
        _db.Members.AnyAsync(m => m.MembershipPlanId == id);

    public async Task<MembershipPlan> AddAsync(MembershipPlan plan)
    {
        _db.MembershipPlans.Add(plan);
        await _db.SaveChangesAsync();
        return plan;
    }

    public async Task UpdateAsync(MembershipPlan plan)
    {
        _db.MembershipPlans.Update(plan);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(MembershipPlan plan)
    {
        _db.MembershipPlans.Remove(plan);
        await _db.SaveChangesAsync();
    }
}