using GymManagementSystem.Models;

namespace GymManagementSystem.Services;

public interface IMemberService
{
    Task<List<MemberResponse>> GetAllAsync();
    Task<MemberResponse> GetByIdAsync(int id);
    Task<MemberResponse> CreateAsync(MemberRequest request);
    Task<MemberResponse> UpdateAsync(int id, MemberRequest request);
    Task DeleteAsync(int id);
}
