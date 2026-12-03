using GymManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Data;

// Sample data for testing with Swagger (turn off with "SeedSampleData": false in appsettings.json).
// Matches the TRD test cases:
//   Member 1 = active membership   (TC-M12, TC-A01, TC-A04)
//   Member 2 = expired membership  (TC-M11 delete is allowed, TC-A07)
//   Member 3 = expired membership  (TC-A03)
public static class DbSeeder
{
    public static async Task SeedAsync(GymDbContext ctx)
    {
        if (!await ctx.MembershipPlans.AnyAsync())
        {
            ctx.MembershipPlans.AddRange(
                new MembershipPlan { Name = "Monthly",   Price = 999m,  DurationInDays = 30 },
                new MembershipPlan { Name = "Quarterly", Price = 2700m, DurationInDays = 90 },
                new MembershipPlan { Name = "Annual",    Price = 9500m, DurationInDays = 365 });
            await ctx.SaveChangesAsync();
        }

        if (await ctx.Members.AnyAsync()) return;

        var shortPlan = await ctx.MembershipPlans.OrderBy(p => p.DurationInDays).FirstOrDefaultAsync();
        var longPlan  = await ctx.MembershipPlans.OrderByDescending(p => p.DurationInDays).FirstOrDefaultAsync();
        if (shortPlan is null || longPlan is null) return;

        var now = DateTime.UtcNow;
        var expiredStart = now.AddDays(-(shortPlan.DurationInDays + 30));

        ctx.Members.AddRange(
            new Member { Name = "Maria Santos", Email = "maria.santos@mail.com", Phone = "09171234567",
                         MembershipPlanId = longPlan.Id,  MembershipStartDate = now },
            new Member { Name = "Pedro Reyes",  Email = "pedro.reyes@mail.com",  Phone = "09181234567",
                         MembershipPlanId = shortPlan.Id, MembershipStartDate = expiredStart },
            new Member { Name = "Ana Lim",      Email = "ana.lim@mail.com",      Phone = "09191234567",
                         MembershipPlanId = shortPlan.Id, MembershipStartDate = expiredStart });
        await ctx.SaveChangesAsync();
    }
}
