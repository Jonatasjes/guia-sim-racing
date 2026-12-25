using GuiaSimRacing.Domain.Entities;
using GuiaSimRacing.Domain.Repositories.User;
using Microsoft.EntityFrameworkCore;

namespace GuiaSimRacing.Infrastructure.DataAccess.Repositories;

internal sealed class UserRepository : IUserReadOnlyRepository, IUserUpdateOnlyRepository
{
    private readonly GuiaSimRacingDbContext _dbContext;

    public UserRepository(GuiaSimRacingDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<User?> GetByEmail(string email)
    {
        // Os dois lados em minúsculas pelo banco, igual ao índice único.
        return await _dbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(user => user.Email.ToLower() == email.ToLower());
    }

    public async Task<User?> GetById(Guid id)
    {
        return await _dbContext.Users.FirstOrDefaultAsync(user => user.Id == id);
    }

    public async Task<bool> TryRegisterFailedAttempt(User user, DateTime? lockedUntil)
    {
        var updated = await _dbContext.Users
            .Where(current => current.Id == user.Id && current.FailedLoginAttempts == user.FailedLoginAttempts)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(current => current.FailedLoginAttempts, current => current.FailedLoginAttempts + 1)
                .SetProperty(current => current.LockedUntil, lockedUntil));

        return updated == 1;
    }

    public async Task ClearFailedAttempts(Guid id)
    {
        await _dbContext.Users
            .Where(user => user.Id == id)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(user => user.FailedLoginAttempts, 0)
                .SetProperty(user => user.LockedUntil, (DateTime?)null));
    }
}
