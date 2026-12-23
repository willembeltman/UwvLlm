using gAPI.Core.Server.Interfaces;
using Microsoft.EntityFrameworkCore;
using UwvLlm.Infrastructure.Data.Entities;

namespace UwvLlm.Infrastructure.Data.UseCases;

public class UsersUseCase(
    IAuthenticationService<User, UwvLlm.Shared.Public.Dtos.State> authenticationService)
    : gAPI.Core.Server.Interfaces.IUseCase<ApplicationDbContext, User, UwvLlm.Shared.Public.Dtos.User, Guid>
{
    private Guid? CurrentUserId => authenticationService.State.User?.Id;

    public async Task<bool> IsAllowedAsync(ApplicationDbContext db, CancellationToken ct) => CurrentUserId != null;
    public async Task<bool> CanListAsync(ApplicationDbContext db, CancellationToken ct) => CurrentUserId != null;
    public async Task<bool> CanCreateAsync(ApplicationDbContext db, CancellationToken ct) => CurrentUserId != null;
    public async Task<bool> CanCreateAsync(ApplicationDbContext db, UwvLlm.Shared.Public.Dtos.User dto, CancellationToken ct) => CurrentUserId != null;
    public async Task<bool> CanReadAsync(ApplicationDbContext db, UwvLlm.Shared.Public.Dtos.User dto, CancellationToken ct) => CurrentUserId != null;
    public async Task<bool> CanUpdateAsync(ApplicationDbContext db, UwvLlm.Shared.Public.Dtos.User dto, CancellationToken ct) => dto.Id == CurrentUserId;
    public async Task<bool> CanDeleteAsync(ApplicationDbContext db, UwvLlm.Shared.Public.Dtos.User dto, CancellationToken ct) => dto.Id == CurrentUserId;

    public async Task<User?> FindByMatchAsync(ApplicationDbContext db, UwvLlm.Shared.Public.Dtos.User dto, CancellationToken ct)
        => await db.Users // Add your filter query
            .FirstOrDefaultAsync(a =>
                a.UserName == dto.UserName, ct);
    public async Task<User?> FindByIdAsync(ApplicationDbContext db, Guid id, CancellationToken ct)
        => await db.Users // Add your filter query
            .FirstOrDefaultAsync(a => a.Id == id, ct);
    public IQueryable<User> ListAll(ApplicationDbContext db)
        => db.Users; // Add your filter query, no need for includes here

    public async Task<bool> AddAsync(ApplicationDbContext db, User entityToAdd, CancellationToken ct)
    {
        await db.Users.AddAsync(entityToAdd, ct);
        await db.SaveChangesAsync(ct);
        return true;
    }
    public async Task<bool> UpdateAsync(ApplicationDbContext db, User updatedEntity, UwvLlm.Shared.Public.Dtos.User dto, CancellationToken ct)
    {
        if (updatedEntity.Id != CurrentUserId) return false;

        await db.SaveChangesAsync(ct);
        return true;
    }
    public async Task<bool> RemoveAsync(ApplicationDbContext db, User entity, CancellationToken ct)
    {
        if (entity.Id != CurrentUserId) return false;

        db.Users.Remove(entity);
        await db.SaveChangesAsync(ct);
        return true;
    }
}
