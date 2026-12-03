// Services/ITrainerService.cs
using GymManagementSystem.DTOs;

namespace GymManagementSystem.Services;

public interface ITrainerService
{
    Task<List<TrainerResponse>> GetAllAsync();
    Task<TrainerResponse> GetByIdAsync(int id);
    Task<TrainerResponse> CreateAsync(TrainerRequest request);
    Task<TrainerResponse> UpdateAsync(int id, TrainerRequest request);
    Task DeleteAsync(int id);
}