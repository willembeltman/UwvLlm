using gAPI.Generated;
using gAPI.Core.Ids;
using Microsoft.EntityFrameworkCore;
using UwvLlm.Infrastructure.Data.Entities;
using MailMessage = UwvLlm.Shared.Public.Dtos.MailMessage;
using UserNotification = UwvLlm.Shared.Public.Dtos.UserNotification;
using UwvLlm.Shared.Public.CrudInterfaces;
using UwvLlm.Shared.Public.Dtos;
using UwvLlm.Shared.Public.Enums;
using UwvLlm.Shared.Public.Interfaces;

namespace UwvLlm.Api.Services;

public class MailApi(
    IAuthenticationService authenticationService,
    IMailMessagesCrudService mailService,
    IDbContextFactory<ApplicationDbContext> factory,
    IBusContext busContext,
    IClientContext clientContext)
    : IMailApi
{
    public async Task SendMail(MailMessage newMail, CancellationToken ct)
    {
        if (authenticationService.State.User == null)
            throw new Exception("User not logged in");

        // Set current user
        newMail.FromUserId = authenticationService.State.User.Id;

        // Create new email in db
        var mailMessageResponse = await mailService.Create(newMail, ct);
        var mailMessage = mailMessageResponse.ThrowIfNull();

        // Get autoresponse
        mailMessage.AutoResponse = await busContext.AutoReplyGeneratorBus
            .ToAny(timeOut: TimeSpan.FromMinutes(5))
            .GetAutoReply(mailMessage, ct);

        // Save autoresponse
        mailMessageResponse = await mailService.Update(mailMessage, ct);
        mailMessage = mailMessageResponse.ThrowIfNull();

        // Create new notification dto for the user
        var userNotification = CreateNotification(mailMessage);

        // Persist the recipient's notification on the trusted server path. The
        // public notification CRUD remains restricted to the signed-in user.
        await using var db = await factory.CreateDbContextAsync(ct);
        var entity = new UwvLlm.Infrastructure.Data.Entities.UserNotification
        {
            UserId = userNotification.UserId,
            ExternalType = userNotification.ExternalType,
            ExternalId = userNotification.ExternalId,
            Title = userNotification.Title,
            Message = userNotification.Message,
            QuickOptions = userNotification.QuickOptions
        };
        db.UserNotifications.Add(entity);
        await db.SaveChangesAsync(ct);
        userNotification.Id = entity.Id;

        // A mail notification is private to the recipient, not a broadcast.
        clientContext.NotificationHub.ToUser(new UserId(entity.UserId.ToString())).OnNotificationReceived(userNotification);
    }
    private static UserNotification CreateNotification(MailMessage mailMessage)
        => new()
        {
            UserId = mailMessage.ToUserId,
            ExternalType = NotificationType.Mail,
            ExternalId = mailMessage.Id.ToString(),
            Title = "Message received",
            Message = $@"Subject: {mailMessage.Subject}

{mailMessage.Content}

==========================
        AUTO-REPLY
==========================

{mailMessage.AutoResponse}

Do you want to auto-reply?",
            QuickOptions = ["Yes", "No", "Modify"]
        };
}