    using GymManagementSystem.Models;

    namespace GymManagementSystem.Repositories;

    public interface IMemberRepository
    {
        Task<List<Member>> GetAllAsync();
        Task<Member?> GetByIdAsync(int id);
        Task<Member?> GetByEmailAsync(string normalizedEmail);
        Task<MembershipPlan?> GetMembershipPlanAsync(int planId);
        Task<Member> AddAsync(Member member);
        Task<Member> UpdateAsync(Member member);
        Task DeleteAsync(Member member);
    }
