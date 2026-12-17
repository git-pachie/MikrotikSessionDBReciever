using System.ComponentModel.DataAnnotations;

namespace MikroTik.SessionAPI.Models;

public sealed class SessionEventRequest
{
    /// <summary>MikroTik router identity (/system identity get name).</summary>
    [Required, StringLength(128, MinimumLength = 1)]
    public string Source { get; init; } = string.Empty;
    [Required, StringLength(128)]
    public string SessionId { get; init; } = string.Empty;

    [Required, StringLength(128)]
    public string PppoeUser { get; init; } = string.Empty;

    [Required, StringLength(45)]
    public string IpAddress { get; init; } = string.Empty;

    [Required, RegularExpression("^[0-9A-Fa-f]{2}(:[0-9A-Fa-f]{2}){5}$")]
    public string MacAddress { get; init; } = string.Empty;

    [Required, RegularExpression("(?i)^(UP|DOWN)$")]
    public string Status { get; init; } = string.Empty;
}
