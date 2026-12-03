using GymManagementSystem.Models;
using GymManagementSystem.Repositories;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace GymManagementSystem.Services;

public class AttendanceService : IAttendanceService
{
    private readonly IAttendanceRepository _repo;
    private readonly IMemberRepository _members;
    private readonly TimeProvider _clock;

    public AttendanceService(IAttendanceRepository repo, IMemberRepository members, TimeProvider clock)
    {
        _repo = repo;
        _members = members;
        _clock = clock;
    }

    public async Task<AttendanceResponse> CheckInAsync(AttendanceRequest request)
    {
        var now = CaptureUtcNow();
        var memberId = request.MemberId!.Value;
        var member = await GetMemberOrThrowAsync(memberId);
        var end = member.MembershipEndDate;

        // Membership is valid on [start, end): exact expiry and future starts are denied.
        if (end is null || now < member.MembershipStartDate || now >= end.Value)
            throw new ForbiddenException("Member cannot check in because the membership is expired or has not started.");

        if (await _repo.GetActiveAsync(memberId) is not null)
            throw AlreadyInside(memberId);

        var attendance = new Attendance
        {
            MemberId = memberId,
            Member = member,
            CheckInTime = now
        };

        try
        {
            return ToResponse(await _repo.AddAsync(attendance));
        }
        catch (DbUpdateException ex) when (IsActiveVisitUniqueViolation(ex))
        {
            // The partial unique index also protects simultaneous check-in requests.
            throw AlreadyInside(memberId);
        }
    }

    public async Task<AttendanceResponse> CheckOutAsync(AttendanceRequest request)
    {
        var now = CaptureUtcNow();
        var memberId = request.MemberId!.Value;
        await GetMemberOrThrowAsync(memberId);
        var attendance = await _repo.GetActiveAsync(memberId)
            ?? throw NoActiveVisit(memberId);

        // Closing an existing visit is allowed even after membership expiry.
        if (now <= attendance.CheckInTime)
            throw new ConflictException("Check-out time must be strictly later than check-in time.");

        if (!await _repo.TryCheckOutAsync(attendance.Id, now))
            throw NoActiveVisit(memberId);

        attendance.CheckOutTime = now;
        return ToResponse(attendance);
    }

    public async Task<List<AttendanceResponse>> GetAllAsync() =>
        (await _repo.GetAllAsync()).Select(ToResponse).ToList();

    public async Task<AttendanceResponse> GetByIdAsync(int id) =>
        ToResponse(await _repo.GetByIdAsync(id)
            ?? throw new NotFoundException($"Attendance with id {id} was not found."));

    public async Task<List<AttendanceResponse>> HistoryAsync(int memberId)
    {
        await GetMemberOrThrowAsync(memberId);
        return (await _repo.GetHistoryAsync(memberId)).Select(ToResponse).ToList();
    }

    public async Task<List<AttendanceResponse>> TodayAsync() =>
        (await _repo.GetCurrentAsync()).Select(ToResponse).ToList();

    private async Task<Member> GetMemberOrThrowAsync(int memberId) =>
        await _members.GetByIdAsync(memberId)
            ?? throw new NotFoundException($"Member with id {memberId} was not found.");

    private DateTime CaptureUtcNow()
    {
        var now = _clock.GetUtcNow().UtcDateTime;
        // PostgreSQL timestamps store microseconds (10 .NET ticks). Match that precision
        // so a clock that has not advanced cannot appear later after a database round-trip.
        return new DateTime(now.Ticks - now.Ticks % 10, DateTimeKind.Utc);
    }

    private static bool IsActiveVisitUniqueViolation(DbUpdateException ex) =>
        ex.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation,
            ConstraintName: "IX_Attendance_MemberId_Active"
        };

    private static ConflictException AlreadyInside(int memberId) =>
        new($"Member with id {memberId} already has an active visit.");

    private static ConflictException NoActiveVisit(int memberId) =>
        new($"Member with id {memberId} has no active visit to check out.");

    private static AttendanceResponse ToResponse(Attendance attendance) => new()
    {
        Id = attendance.Id,
        MemberId = attendance.MemberId,
        MemberName = attendance.Member.Name,
        CheckInTime = attendance.CheckInTime,
        CheckOutTime = attendance.CheckOutTime
    };
}
