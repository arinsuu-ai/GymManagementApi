using System.Text.RegularExpressions;
using GymManagementSystem.Models;
using GymManagementSystem.Repositories;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace GymManagementSystem.Services;

public class MemberService : IMemberService
{
    private readonly IMemberRepository _repo;

    public MemberService(IMemberRepository repo) => _repo = repo;

    // API-M2
    public async Task<List<MemberResponse>> GetAllAsync()
    {
        var members = await _repo.GetAllAsync();
        return members.Select(ToResponse).ToList();
    }

    // API-M3
    public async Task<MemberResponse> GetByIdAsync(int id)
    {
        var member = await _repo.GetByIdAsync(id)
            ?? throw new NotFoundException($"Member with id {id} was not found.");
        return ToResponse(member);
    }

    // API-M1  (FR-20, FR-26, FR-27, FR-28)
    public async Task<MemberResponse> CreateAsync(MemberRequest request)
    {
        var plan = await GetPlanOrThrowAsync(request.MembershipPlanId!.Value);   // FR-28 -> 404
        var email = NormalizeEmail(request.Email);

        if (await _repo.GetByEmailAsync(email) != null)                          // FR-26 -> 409
            throw EmailTaken(email);

        var member = new Member
        {
            Name = NormalizeName(request.Name),
            Email = email,
            Phone = request.Phone.Trim(),
            MembershipPlanId = plan.Id,
            MembershipPlan = plan,
            MembershipStartDate = DateTime.UtcNow
        };

        try
        {
            return ToResponse(await _repo.AddAsync(member));
        }
        catch (DbUpdateException ex) when (IsUniqueViolation(ex))                // two requests at the same time
        {
            throw EmailTaken(email);
        }
        catch (DbUpdateException ex) when (IsForeignKeyViolation(ex))            // plan deleted meanwhile
        {
            throw PlanMissing(plan.Id);
        }
    }

    // API-M4  (FR-23, FR-26, FR-27, FR-28)
    public async Task<MemberResponse> UpdateAsync(int id, MemberRequest request)
    {
        var member = await _repo.GetByIdAsync(id)
            ?? throw new NotFoundException($"Member with id {id} was not found.");

        var plan = await GetPlanOrThrowAsync(request.MembershipPlanId!.Value);
        var email = NormalizeEmail(request.Email);

        var existing = await _repo.GetByEmailAsync(email);
        if (existing != null && existing.Id != id)
            throw EmailTaken(email);

        // A new plan means a new membership period starting now.
        if (member.MembershipPlanId != plan.Id)
            member.MembershipStartDate = DateTime.UtcNow;

        member.Name = NormalizeName(request.Name);
        member.Email = email;
        member.Phone = request.Phone.Trim();
        member.MembershipPlanId = plan.Id;
        member.MembershipPlan = plan;

        try
        {
            return ToResponse(await _repo.UpdateAsync(member));
        }
        catch (DbUpdateException ex) when (IsUniqueViolation(ex))
        {
            throw EmailTaken(email);
        }
        catch (DbUpdateException ex) when (IsForeignKeyViolation(ex))
        {
            throw PlanMissing(plan.Id);
        }
    }

    // API-M5  (FR-24, FR-29)
    public async Task DeleteAsync(int id)
    {
        var member = await _repo.GetByIdAsync(id)
            ?? throw new NotFoundException($"Member with id {id} was not found.");

        if (member.IsMembershipActive)                                           // FR-29 -> 409
            throw new ConflictException(
                $"Member cannot be deleted because the membership is still active until {member.MembershipEndDate:yyyy-MM-dd}.");

        try
        {
            await _repo.DeleteAsync(member);
        }
        catch (DbUpdateException ex) when (IsForeignKeyViolation(ex))
        {
            // e.g. the member still has attendance records
            throw new ConflictException(
                "Member cannot be deleted because other records (such as attendance) still reference this member.");
        }
    }

    // ---------- helpers ----------

    private async Task<MembershipPlan> GetPlanOrThrowAsync(int planId) =>
        await _repo.GetMembershipPlanAsync(planId) ?? throw PlanMissing(planId);   // FR-28 -> 404 (TC-M05)

    private static NotFoundException PlanMissing(int planId) =>
        new($"Membership plan with id {planId} does not exist.");

    private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();

    private static string NormalizeName(string name) => Regex.Replace(name.Trim(), @"\s+", " ");

    private static ConflictException EmailTaken(string email) =>
        new($"A member with email '{email}' already exists.");

    private static bool IsUniqueViolation(DbUpdateException ex) =>
        ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation };

    private static bool IsForeignKeyViolation(DbUpdateException ex) =>
        ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.ForeignKeyViolation };

    private static MemberResponse ToResponse(Member m) => new()
    {
        Id = m.Id,
        Name = m.Name,
        Email = m.Email,
        Phone = m.Phone,
        MembershipPlanId = m.MembershipPlanId,
        MembershipPlanName = m.MembershipPlan?.Name,
        MembershipStartDate = m.MembershipStartDate,
        MembershipEndDate = m.MembershipEndDate,
        IsMembershipActive = m.IsMembershipActive
    };
}
