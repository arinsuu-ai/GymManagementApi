// Services/TrainerService.cs
using GymManagementSystem.DTOs;
using GymManagementSystem.Exceptions;
using GymManagementSystem.Models;
using GymManagementSystem.Repositories;

namespace GymManagementSystem.Services;

public class TrainerService : ITrainerService
{
    private readonly ITrainerRepository _repo;

    public TrainerService(ITrainerRepository repo)
    {
        _repo = repo;
    }

    public async Task<List<TrainerResponse>> GetAllAsync() =>
        (await _repo.GetAllAsync()).Select(ToResponse).ToList();

    public async Task<TrainerResponse> GetByIdAsync(int id)
    {
        var trainer = await _repo.GetByIdAsync(id)
            ?? throw new TrainerNotFoundException("Trainer not found.");
        return ToResponse(trainer);
    }

    public async Task<TrainerResponse> CreateAsync(TrainerRequest request)
    {
        var name = request.Name.Trim();
        var phone = request.Phone.Trim();

        if (await _repo.DuplicateExistsAsync(name, phone))
            throw new TrainerConflictException("Duplicate trainer (name and phone already exist).");

        var trainer = await _repo.AddAsync(new Trainer
        {
            Name = name,
            Specialty = request.Specialty.Trim(),
            Phone = phone,
            IsActive = request.IsActive
        });
        return ToResponse(trainer);
    }

    public async Task<TrainerResponse> UpdateAsync(int id, TrainerRequest request)
    {
        var trainer = await _repo.GetByIdAsync(id)
            ?? throw new TrainerNotFoundException("Trainer not found.");

        var name = request.Name.Trim();
        var phone = request.Phone.Trim();

        if (await _repo.DuplicateExistsAsync(name, phone, id))
            throw new TrainerConflictException("Duplicate trainer (name and phone already exist).");

        trainer.Name = name;
        trainer.Specialty = request.Specialty.Trim();
        trainer.Phone = phone;
        trainer.IsActive = request.IsActive;

        await _repo.UpdateAsync(trainer);
        return ToResponse(trainer);
    }

    public async Task DeleteAsync(int id)
    {
        var trainer = await _repo.GetByIdAsync(id)
            ?? throw new TrainerNotFoundException("Trainer not found.");
        await _repo.DeleteAsync(trainer);
    }

    private static TrainerResponse ToResponse(Trainer t) => new()
    {
        Id = t.Id,
        Name = t.Name,
        Specialty = t.Specialty,
        Phone = t.Phone,
        IsActive = t.IsActive
    };
}