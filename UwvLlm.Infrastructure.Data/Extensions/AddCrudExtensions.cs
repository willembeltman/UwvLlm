using gAPI.Core.Server.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using UwvLlm.Infrastructure.Data.Entities;
using UwvLlm.Infrastructure.Data.Mappings;
using UwvLlm.Infrastructure.Data.UseCases;

namespace UwvLlm.Infrastructure.Data.Extensions;

public static class AddCrudExtensions
{
    public static IServiceCollection AddCrudUseCases(this IServiceCollection services)
    {
        services.AddScoped<IUseCase<ApplicationDbContext, MailMessage, UwvLlm.Shared.Public.Dtos.MailMessage, Guid>, MailMessagesUseCase>();
        services.AddScoped<IUseCase<ApplicationDbContext, UserNotification, UwvLlm.Shared.Public.Dtos.UserNotification, long>, UserNotificationsUseCase>();
        services.AddScoped<IUseCase<ApplicationDbContext, User, UwvLlm.Shared.Public.Dtos.User, Guid>, UsersUseCase>();
        return services;
    }

    public static IServiceCollection AddCrudMappings(this IServiceCollection services)
    {
        services.AddScoped<Mapping<ApplicationDbContext, MailMessage, UwvLlm.Shared.Public.Dtos.MailMessage>, MailMessagesMapping>();
        services.AddScoped<Mapping<ApplicationDbContext, UserNotification, UwvLlm.Shared.Public.Dtos.UserNotification>, UserNotificationsMapping>();
        services.AddScoped<Mapping<ApplicationDbContext, User, UwvLlm.Shared.Public.Dtos.User>, UsersMapping>();
        return services;
    }
}