using gAPI.Core.Attributes;
using gAPI.Core.Enums;
using gAPI.Core.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace UwvLlm.Shared.Public.Dtos;

public class MailMessage : ICrudEntity
{
    [Key]
    public Guid Id { get; set; }
    [IsForeignKey(typeof(User))]
    public Guid FromUserId { get; set; }
    [IsForeignName(nameof(FromUserId))]
    public string? FromUserName { get; set; }
    [IsForeignKey(typeof(User))]
    public Guid ToUserId { get; set; }
    [IsForeignName(nameof(ToUserId))]
    public string? ToUserName { get; set; }
    [Required]
    [IsName]
    public string Subject { get; set; } = string.Empty;
    [IsName(" (", FormattingOption.dd_MM_yyyy_HH_mm, ")")]
    public System.DateTimeOffset Date { get; set; }
    [Required]
    public string Content { get; set; } = string.Empty;
    public string? AutoResponse { get; set; }
    [IsReadOnly]
    public bool CanUpdate { get; set; }
    [IsReadOnly]
    public bool CanDelete { get; set; }
    public override string ToString() => string.Join(" ", new string[] { ("" + Subject + ""), (" (" + ("0" + Date.Day).Substring(("0" + Date.Day).Length - 2) + "-" + ("0" + Date.Month).Substring(("0" + Date.Month).Length - 2) + "-" + (Date.Year) + " " + ("0" + Date.Hour).Substring(("0" + Date.Hour).Length - 2) + ":" + ("0" + Date.Minute).Substring(("0" + Date.Minute).Length - 2) + ")") });
}