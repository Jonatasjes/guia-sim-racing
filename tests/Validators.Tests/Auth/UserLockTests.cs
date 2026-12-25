using GuiaSimRacing.Domain.Entities;
using Shouldly;

namespace Validators.Tests.Auth;

public class UserLockTests
{
    private static readonly DateTime NOW = new(2026, 12, 25, 12, 0, 0, DateTimeKind.Utc);

    [Theory]
    [InlineData(0, null)]
    [InlineData(3, null)]
    [InlineData(4, 1)]
    [InlineData(5, 2)]
    [InlineData(7, 8)]
    [InlineData(8, 15)]
    [InlineData(int.MaxValue - 1, 15)]
    public void LockGrowsWithEachFailure(int previousFailures, int? expectedMinutes)
    {
        var user = new User { FailedLoginAttempts = previousFailures };

        user.GetLockForNextFailure(NOW).ShouldBe(expectedMinutes is null ? null : NOW.AddMinutes(expectedMinutes.Value));
    }

    [Fact]
    public void LockEndsAtTheInformedTime()
    {
        var user = new User { LockedUntil = NOW };

        user.IsLocked(NOW.AddSeconds(-1)).ShouldBeTrue();
        user.IsLocked(NOW).ShouldBeFalse();
        new User().IsLocked(NOW).ShouldBeFalse();
    }
}
