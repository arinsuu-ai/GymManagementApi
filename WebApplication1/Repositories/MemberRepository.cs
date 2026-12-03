using GymManagementSystem.Data;
using GymManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Repositories;

public class MemberRepository : IMemberRepository
{
    private readonly GymDbContext _context;

    public MemberRepository(GymDbContext context) => _context = context;

    public Task<List<Member>> GetAllAsync() =>
        _context.Members
            .Include(m => m.MembershipPlan)
            .AsNoTracking()
            .OrderBy(m => m.Id)
            .ToListAsync();

    public Task<Member?> GetByIdAsync(int id) =>
        _context.Members
            .Include(m => m.MembershipPlan)
            .FirstOrDefaultAsync(m => m.Id == id);

    // Emails are stored in lowercase, so the caller passes a normalized (lowercase) email.
    public Task<Member?> GetByEmailAsync(string normalizedEmail) =>
        _context.Members.AsNoTracking().FirstOrDefaultAsync(m => m.Email == normalizedEmail);

    public Task<MembershipPlan?> GetMembershipPlanAsync(int planId) =>
        _context.MembershipPlans.FirstOrDefaultAsync(p => p.Id == planId);

    public async Task<Member> AddAsync(Member member)
    {
        _context.Members.Add(member);
        await _context.SaveChangesAsync();
        return member;
    }

    public async Task<Member> UpdateAsync(Member member)
    {
        await _context.SaveChangesAsync();
        return member;
    }

    public async Task DeleteAsync(Member member)
    {
        _context.Members.Remove(member);
        await _context.SaveChangesAsync();
    }
}
