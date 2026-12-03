using GymManagementSystem.Api.DTOs;
using GymManagementSystem.Models;

namespace GymManagementSystem.Api.Services;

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
