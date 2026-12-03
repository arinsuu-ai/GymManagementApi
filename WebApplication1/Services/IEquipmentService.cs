// Services/IEquipmentService.cs
using GymManagementSystem.Services;
using GymManagementSystem.DTOs;
using GymManagementSystem.Models;

namespace GymManagementSystem.Services;

public interface IEquipmentService
{
    Task<ServiceResult<List<Equipment>>> GetAllAsync();
    Task<ServiceResult<Equipment>> GetByIdAsync(int id);
    Task<ServiceResult<Equipment>> CreateAsync(EquipmentRequest request);
    Task<ServiceResult<Equipment>> UpdateAsync(int id, EquipmentRequest request);
    Task<ServiceResult<bool>> DeleteAsync(int id);
    Task<ServiceResult<Equipment>> UpdateStatusAsync(int id, string? status);
    Task<ServiceResult<List<Equipment>>> GetDueForMaintenanceAsync();
}