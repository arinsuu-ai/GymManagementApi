using GymManagementSystem.Models;

namespace GymManagementSystem.Services;

public interface IAttendanceService
{
    Task<AttendanceResponse> CheckInAsync(AttendanceRequest request);
    Task<AttendanceResponse> CheckOutAsync(AttendanceRequest request);
    Task<List<AttendanceResponse>> GetAllAsync();
    Task<AttendanceResponse> GetByIdAsync(int id);
    Task<List<AttendanceResponse>> HistoryAsync(int memberId);
    Task<List<AttendanceResponse>> TodayAsync();
}
