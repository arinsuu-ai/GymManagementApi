using GymManagementSystem.Models;

namespace GymManagementSystem.Repositories;

public interface IAttendanceRepository
{
    Task<List<Attendance>> GetAllAsync();
    Task<Attendance?> GetByIdAsync(int id);
    Task<List<Attendance>> GetHistoryAsync(int memberId);
    Task<List<Attendance>> GetCurrentAsync();
    Task<Attendance?> GetActiveAsync(int memberId);
    Task<Attendance> AddAsync(Attendance attendance);
    Task<bool> TryCheckOutAsync(int id, DateTime checkOutTime);
    // Repositories/IAttendanceRepository.cs  (add this line)
    Task<bool> UpdateTimesAsync(int id, DateTime checkIn, DateTime checkOut);
}
