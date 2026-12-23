using gAPI.Core.Server.Interfaces;
using Microsoft.EntityFrameworkCore;
using UwvLlm.Infrastructure.Data.Entities;

namespace UwvLlm.Infrastructure.Data.UseCases;

public class UserNotificationsUseCase(
    IAuthenticationService<User, UwvLlm.Shared.Public.Dtos.State> authenticationService)
    : gAPI.Core.Server.Interfaces.IUseCase<ApplicationDbContext, UserNotification, UwvLlm.Shared.Public.Dtos.UserNotification, long>
{
    private Guid? CurrentUserId => authenticationService.State.User?.Id;

    public async Task<bool> IsAllowedAsync(ApplicationDbContext db, CancellationToken ct) => CurrentUserId != null;
    public async Task<bool> CanListAsync(ApplicationDbContext db, CancellationToken ct) => CurrentUserId != null;
    public async Task<bool> CanCreateAsync(ApplicationDbContext db, CancellationToken ct) => authenticationService.State.User != null;
    public async Task<bool> CanCreateAsync(ApplicationDbContext db, UwvLlm.Shared.Public.Dtos.UserNotification dto, CancellationToken ct) => CurrentUserId != null;
    public async Task<bool> CanReadAsync(ApplicationDbContext db, UwvLlm.Shared.Public.Dtos.UserNotification dto, CancellationToken ct) => dto.UserId == CurrentUserId;
    public async Task<bool> CanUpdateAsync(ApplicationDbContext db, UwvLlm.Shared.Public.Dtos.UserNotification dto, CancellationToken ct) => dto.UserId == CurrentUserId;
    public async Task<bool> CanDeleteAsync(ApplicationDbContext db, UwvLlm.Shared.Public.Dtos.UserNotification dto, CancellationToken ct) => dto.UserId == CurrentUserId;

    public async Task<UserNotification?> FindByMatchAsync(ApplicationDbContext db, UwvLlm.Shared.Public.Dtos.UserNotification dto, CancellationToken ct)
        => null; // If you implement this, also use includes
    public async Task<UserNotification?> FindByIdAsync(ApplicationDbContext db, long id, CancellationToken ct)
        => await ListAll(db)
            .Include(a => a.User)
            .FirstOrDefaultAsync(a => a.Id == id, ct);
    public IQueryable<UserNotification> ListAll(ApplicationDbContext db)
    {
        var currentUserId = CurrentUserId;
        if (currentUserId == null)
        {
            return db.UserNotifications.Where(a => false);
        }

        return db.UserNotifications.Where(a => a.UserId == currentUserId);
    }

    public async Task<bool> AddAsync(ApplicationDbContext db, UserNotification entityToAdd, CancellationToken ct)
    {
        var currentUserId = CurrentUserId;
        if (currentUserId == null) return false;

        entityToAdd.UserId = currentUserId.Value;
        entityToAdd.User = null;

        await db.UserNotifications.AddAsync(entityToAdd, ct);
        await db.SaveChangesAsync(ct);
        return true;
    }
    public async Task<bool> UpdateAsync(ApplicationDbContext db, UserNotification updatedEntity, UwvLlm.Shared.Public.Dtos.UserNotification dto, CancellationToken ct)
    {
        var userId = db.Entry(updatedEntity).Property(a => a.UserId).OriginalValue;
        if (CurrentUserId != userId) return false;

        updatedEntity.UserId = userId;
        updatedEntity.User = null;

        await db.SaveChangesAsync(ct);
        return true;
    }
    public async Task<bool> RemoveAsync(ApplicationDbContext db, UserNotification entity, CancellationToken ct)
    {
        if (CurrentUserId != entity.UserId) return false;

        db.UserNotifications.Remove(entity);
        await db.SaveChangesAsync(ct);
        return true;
    }
}
