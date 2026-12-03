using GymManagementSystem.Data;
using GymManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Repositories;

public class AttendanceRepository : IAttendanceRepository
{
    private readonly GymDbContext _context;

    public AttendanceRepository(GymDbContext context) => _context = context;

    public Task<List<Attendance>> GetAllAsync() =>
        WithMembers()
            .OrderByDescending(a => a.CheckInTime)
            .ThenByDescending(a => a.Id)
            .ToListAsync();

    public Task<Attendance?> GetByIdAsync(int id) =>
        WithMembers().FirstOrDefaultAsync(a => a.Id == id);

    public Task<List<Attendance>> GetHistoryAsync(int memberId) =>
        WithMembers()
            .Where(a => a.MemberId == memberId)
            .OrderByDescending(a => a.CheckInTime)
            .ThenByDescending(a => a.Id)
            .ToListAsync();

    // Current occupants include visits opened before midnight.
    public Task<List<Attendance>> GetCurrentAsync() =>
        WithMembers()
            .Where(a => a.CheckOutTime == null)
            .OrderByDescending(a => a.CheckInTime)
            .ThenByDescending(a => a.Id)
            .ToListAsync();

    public Task<Attendance?> GetActiveAsync(int memberId) =>
        WithMembers().FirstOrDefaultAsync(a => a.MemberId == memberId && a.CheckOutTime == null);

    public async Task<Attendance> AddAsync(Attendance attendance)
    {
        _context.Attendance.Add(attendance);
        await _context.SaveChangesAsync();
        return attendance;
    }

    public async Task<bool> TryCheckOutAsync(int id, DateTime checkOutTime)
    {
        // One conditional UPDATE makes exactly one concurrent checkout succeed.
        var changed = await _context.Attendance
            .Where(a => a.Id == id && a.CheckOutTime == null && a.CheckInTime < checkOutTime)
            .ExecuteUpdateAsync(setters => setters.SetProperty(a => a.CheckOutTime, (DateTime?)checkOutTime));
        return changed == 1;
    }

    // Repositories/AttendanceRepository.cs  (add this method)
    public async Task<bool> UpdateTimesAsync(int id, DateTime checkIn, DateTime checkOut)
    {
        // Only an open visit can be closed.
        var changed = await _context.Attendance
            .Where(a => a.Id == id && a.CheckOutTime == null)
            .ExecuteUpdateAsync(s => s
                .SetProperty(a => a.CheckInTime, checkIn)
                .SetProperty(a => a.CheckOutTime, (DateTime?)checkOut));
        return changed == 1;
    }

    private IQueryable<Attendance> WithMembers() =>
        _context.Attendance.AsNoTracking().Include(a => a.Member);
}
