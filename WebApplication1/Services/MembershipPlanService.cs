// Services/MembershipPlanService.cs
using System.Text.RegularExpressions;
using GymManagementSystem.DTOs;
using GymManagementSystem.Exceptions;
using GymManagementSystem.Models;
using GymManagementSystem.Repositories;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace GymManagementSystem.Services;

public class MembershipPlanService : IMembershipPlanService
{
    // Limits that match the database columns (GymDbContext) so bad input returns 400, not a 500.
    private const int MaxNameLength = 100;                 // Name: varchar(100)
    private const decimal MaxPrice = 99_999_999.99m;       // Price: numeric(10,2)
    private const int MaxDurationInDays = 3650;            // 10 years; keeps member end dates valid

    private readonly IMembershipPlanRepository _repo;

    public MembershipPlanService(IMembershipPlanRepository repo)
    {
        _repo = repo;
    }

    // API-P2 (FR-31)
    public async Task<List<MembershipPlanResponseDto>> GetAllAsync() =>
        (await _repo.GetAllAsync()).Select(ToDto).ToList();

    // API-P3 (FR-32)
    public async Task<MembershipPlanResponseDto> GetByIdAsync(int id)
    {
        var plan = await _repo.GetByIdAsync(id) ?? throw NotFound(id);
        return ToDto(plan);
    }

    // API-P1 (FR-30, FR-35, FR-36, FR-37, FR-38)
    public async Task<MembershipPlanResponseDto> CreateAsync(CreateMembershipPlanDto dto)
    {
        var (name, price, days) = Validate(dto.Name, dto.Price, dto.DurationInDays);

        if (await _repo.NameExistsAsync(name))                                  // FR-35 -> 409 (TC-P05)
            throw DuplicateName(name);

        var plan = await _repo.AddAsync(new MembershipPlan
        {
            Name = name,
            Price = price,
            DurationInDays = days
        });
        return ToDto(plan);
    }

    // API-P4 (FR-33, FR-35, FR-38)
    public async Task<MembershipPlanResponseDto> UpdateAsync(int id, UpdateMembershipPlanDto dto)
    {
        var plan = await _repo.GetByIdAsync(id) ?? throw NotFound(id);          // TC-P09 -> 404

        // Same rules as create: price must not be negative (0 is allowed), duration > 0.
        var (name, price, days) = Validate(dto.Name, dto.Price, dto.DurationInDays);

        if (await _repo.NameExistsAsync(name, id))                              // FR-35 -> 409
            throw DuplicateName(name);

        plan.Name = name;
        plan.Price = price;
        plan.DurationInDays = days;
        await _repo.UpdateAsync(plan);
        return ToDto(plan);
    }

    // API-P5 (FR-34, FR-39)
    public async Task DeleteAsync(int id)
    {
        var plan = await _repo.GetByIdAsync(id) ?? throw NotFound(id);

        if (await _repo.IsAssignedToMemberAsync(id))                            // FR-39 -> 409 (TC-P10)
            throw AssignedToMember();

        try
        {
            await _repo.DeleteAsync(plan);
        }
        catch (DbUpdateException ex) when (
            ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.ForeignKeyViolation })
        {
            // A member was assigned to this plan between the check and the delete.
            throw AssignedToMember();
        }
    }

    // FR-38: validate name, price and duration (TRD 6.3). Messages follow TC-P02 to TC-P04.
    private static (string name, decimal price, int days) Validate(string? name, decimal? price, int? days)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new PlanValidationException("Name is required.");

        var trimmed = Regex.Replace(name.Trim(), @"\s+", " ");
        if (trimmed.Length > MaxNameLength)
            throw new PlanValidationException($"Name must not exceed {MaxNameLength} characters.");
        if (!Regex.IsMatch(trimmed, @"^[\p{L}\p{N} \-]+$"))
            throw new PlanValidationException("Name may only contain letters, numbers, spaces and hyphens.");

        if (price is null)
            throw new PlanValidationException("Price is required.");
        if (price < 0)
            throw new PlanValidationException("Invalid price. Price must not be negative.");
        if (price > MaxPrice)
            throw new PlanValidationException($"Invalid price. Price must not exceed {MaxPrice:N2}.");
        if (decimal.Round(price.Value, 2) != price.Value)
            throw new PlanValidationException("Invalid price. Price can have at most 2 decimal places.");

        if (days is null)
            throw new PlanValidationException("Duration in days is required.");
        if (days <= 0)
            throw new PlanValidationException("Duration must be greater than 0.");
        if (days > MaxDurationInDays)
            throw new PlanValidationException($"Duration must not exceed {MaxDurationInDays} days.");

        return (trimmed, price.Value, days.Value);
    }

    private static PlanNotFoundException NotFound(int id) =>
        new($"Membership plan with id {id} was not found.");

    private static PlanConflictException DuplicateName(string name) =>
        new($"A membership plan named '{name}' already exists.");

    private static PlanConflictException AssignedToMember() =>
        new("Cannot delete a membership plan that is assigned to a member.");

    private static MembershipPlanResponseDto ToDto(MembershipPlan p) => new()
    {
        Id = p.Id,
        Name = p.Name,
        Price = p.Price,
        DurationInDays = p.DurationInDays
    };
}
