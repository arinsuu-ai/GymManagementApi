// Services/MembershipPlanService.cs
using GymManagementSystem.DTOs;
using GymManagementSystem.Exceptions;
using GymManagementSystem.Models;
using GymManagementSystem.Repositories;
using System.Text.RegularExpressions;

namespace GymManagementSystem.Services;

public class MembershipPlanService : IMembershipPlanService
{
    private readonly IMembershipPlanRepository _repo;

    public MembershipPlanService(IMembershipPlanRepository repo)
    {
        _repo = repo;
    }

    public async Task<List<MembershipPlanResponseDto>> GetAllAsync() =>
        (await _repo.GetAllAsync()).Select(ToDto).ToList();

    public async Task<MembershipPlanResponseDto> GetByIdAsync(int id)
    {
        var plan = await _repo.GetByIdAsync(id)
            ?? throw new PlanNotFoundException($"Membership plan {id} not found.");
        return ToDto(plan);
    }

    public async Task<MembershipPlanResponseDto> CreateAsync(CreateMembershipPlanDto dto)
    {
        var (name, price, days) = Validate(dto.Name, dto.Price, dto.DurationInDays);

        if (await _repo.NameExistsAsync(name))
            throw new PlanConflictException($"A membership plan named '{name}' already exists.");

        var plan = await _repo.AddAsync(new MembershipPlan
        {
            Name = name,
            Price = price,
            DurationInDays = days
        });
        return ToDto(plan);
    }

    public async Task<MembershipPlanResponseDto> UpdateAsync(int id, UpdateMembershipPlanDto dto)
    {
        var plan = await _repo.GetByIdAsync(id)
            ?? throw new PlanNotFoundException($"Membership plan {id} not found.");

        var (name, price, days) = Validate(dto.Name, dto.Price, dto.DurationInDays);

        if (price == 0)
            throw new PlanValidationException("Invalid price. Price must be greater than 0.");

        if (await _repo.NameExistsAsync(name, id))
            throw new PlanConflictException($"A membership plan named '{name}' already exists.");

        plan.Name = name;
        plan.Price = price;
        plan.DurationInDays = days;
        await _repo.UpdateAsync(plan);
        return ToDto(plan);
    }

    public async Task DeleteAsync(int id)
    {
        var plan = await _repo.GetByIdAsync(id)
            ?? throw new PlanNotFoundException($"Membership plan {id} not found.");

        if (await _repo.IsAssignedToMemberAsync(id))
            throw new PlanConflictException("Cannot delete a membership plan that is assigned to a member.");

        await _repo.DeleteAsync(plan);
    }

    // Replace Validate

    private static (string name, decimal price, int days) Validate(string? name, decimal? price, int? days)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new PlanValidationException("Name is required.");

        var trimmed = name.Trim();

        if (trimmed.Length > 100)
            throw new PlanValidationException("Name must not exceed 100 characters.");

        if (!NamePattern.IsMatch(trimmed))
            throw new PlanValidationException("Name may only contain letters, numbers, and spaces.");

        if (price is null || price < 0)
            throw new PlanValidationException("Invalid price.");

        if (days is null || days <= 0)
            throw new PlanValidationException("Duration must be greater than 0.");

        return (trimmed, price.Value, days.Value);
    }


    // Add inside the class, above Validate
    // Letters, numbers and spaces only (no special characters).
    private static readonly Regex NamePattern = new(@"^[\p{L}\p{N} ]+$", RegexOptions.Compiled);

    private static MembershipPlanResponseDto ToDto(MembershipPlan p) => new()
    {
        Id = p.Id,
        Name = p.Name,
        Price = p.Price,
        DurationInDays = p.DurationInDays
    };
}