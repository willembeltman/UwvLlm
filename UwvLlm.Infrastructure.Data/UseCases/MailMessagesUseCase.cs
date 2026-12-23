using gAPI.Core.Server.Interfaces;
using Microsoft.EntityFrameworkCore;
using UwvLlm.Infrastructure.Data.Entities;

namespace UwvLlm.Infrastructure.Data.UseCases;

public class MailMessagesUseCase(
    IAuthenticationService<User, UwvLlm.Shared.Public.Dtos.State> authenticationService)
    : gAPI.Core.Server.Interfaces.IUseCase<ApplicationDbContext, MailMessage, UwvLlm.Shared.Public.Dtos.MailMessage, Guid>
{
    private Guid? CurrentUserId => authenticationService.State.User?.Id;

    public async Task<bool> IsAllowedAsync(ApplicationDbContext db, CancellationToken ct) => CurrentUserId != null;
    public async Task<bool> CanListAsync(ApplicationDbContext db, CancellationToken ct) => CurrentUserId != null;
    public async Task<bool> CanCreateAsync(ApplicationDbContext db, CancellationToken ct) => authenticationService.State.User != null;
    public async Task<bool> CanCreateAsync(ApplicationDbContext db, UwvLlm.Shared.Public.Dtos.MailMessage dto, CancellationToken ct) => true; // All emails will be created by the current user, so no need to check the dto
    public async Task<bool> CanReadAsync(ApplicationDbContext db, UwvLlm.Shared.Public.Dtos.MailMessage dto, CancellationToken ct)
        => IsCurrentUserParticipant(dto);
    public async Task<bool> CanUpdateAsync(ApplicationDbContext db, UwvLlm.Shared.Public.Dtos.MailMessage dto, CancellationToken ct)
        => IsCurrentUserParticipant(dto);
    public async Task<bool> CanDeleteAsync(ApplicationDbContext db, UwvLlm.Shared.Public.Dtos.MailMessage dto, CancellationToken ct)
        => IsCurrentUserParticipant(dto);

    public async Task<MailMessage?> FindByMatchAsync(ApplicationDbContext db, UwvLlm.Shared.Public.Dtos.MailMessage dto, CancellationToken ct)
        => null; // If you implement this, also use includes
    public async Task<MailMessage?> FindByIdAsync(ApplicationDbContext db, Guid id, CancellationToken ct)
        => await ListAll(db)
            .Include(a => a.FromUser)
            .Include(a => a.ToUser)
            .FirstOrDefaultAsync(a => a.Id == id, ct);
    public IQueryable<MailMessage> ListAll(ApplicationDbContext db)
    {
        var currentUserId = CurrentUserId;
        if (currentUserId == null)
        {
            return db.MailMessages.Where(a => false);
        }

        return db.MailMessages.Where(a => a.FromUserId == currentUserId || a.ToUserId == currentUserId);
    }

    public async Task<bool> AddAsync(ApplicationDbContext db, MailMessage entityToAdd, CancellationToken ct)
    {
        var currentUserId = CurrentUserId;
        if (currentUserId == null) return false;

        entityToAdd.FromUserId = currentUserId.Value;
        entityToAdd.FromUser = null!;

        await db.MailMessages.AddAsync(entityToAdd, ct);
        await db.SaveChangesAsync(ct);
        return true;
    }
    public async Task<bool> UpdateAsync(ApplicationDbContext db, MailMessage updatedEntity, UwvLlm.Shared.Public.Dtos.MailMessage dto, CancellationToken ct)
    {
        var entry = db.Entry(updatedEntity);
        var fromUserId = entry.Property(a => a.FromUserId).OriginalValue;
        var toUserId = entry.Property(a => a.ToUserId).OriginalValue;

        // Todo system inbouwen
        //if (CurrentUserId != fromUserId && CurrentUserId != toUserId) return false;

        updatedEntity.FromUserId = fromUserId;
        updatedEntity.ToUserId = toUserId;
        //updatedEntity.FromUser = null!;
        //updatedEntity.ToUser = null!;

        await db.SaveChangesAsync(ct);
        return true;
    }
    public async Task<bool> RemoveAsync(ApplicationDbContext db, MailMessage entity, CancellationToken ct)
    {
        if (CurrentUserId != entity.FromUserId && CurrentUserId != entity.ToUserId) return false;

        db.MailMessages.Remove(entity);
        await db.SaveChangesAsync(ct);
        return true;
    }

    private bool IsCurrentUserParticipant(UwvLlm.Shared.Public.Dtos.MailMessage dto)
        => CurrentUserId != null && (dto.FromUserId == CurrentUserId || dto.ToUserId == CurrentUserId);
}
