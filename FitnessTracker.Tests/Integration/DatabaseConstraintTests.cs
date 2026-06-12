using FitnessTracker.Models.Entities;
using FitnessTracker.Tests.TestSupport;
using Microsoft.EntityFrameworkCore;

namespace FitnessTracker.Tests.Integration;

public class DatabaseConstraintTests
{
    [Fact]
    public async Task WeightLog_HasUniqueUserAndDateConstraint()
    {
        await using var database = new SqliteTestDatabase();
        await using var context = await database.CreateContextAsync();
        var user = new ApplicationUser
        {
            Id = "user-1",
            UserName = "user1@fitness.local",
            Email = "user1@fitness.local"
        };
        context.Users.Add(user);
        context.WeightLogs.Add(new WeightLog
        {
            UserId = user.Id,
            Date = new DateTime(2026, 6, 9),
            Weight = 82m
        });
        await context.SaveChangesAsync();

        context.WeightLogs.Add(new WeightLog
        {
            UserId = user.Id,
            Date = new DateTime(2026, 6, 9),
            Weight = 81.5m
        });

        await Assert.ThrowsAsync<DbUpdateException>(() => context.SaveChangesAsync());
    }
}
