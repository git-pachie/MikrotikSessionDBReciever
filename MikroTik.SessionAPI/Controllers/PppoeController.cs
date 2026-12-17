using System.Net;
using Microsoft.AspNetCore.Mvc;
using MikroTik.SessionAPI.Models;
using MikroTik.SessionAPI.Services;
namespace MikroTik.SessionAPI.Controllers;

[ApiController]
[Route("api/pppoe")]
public sealed class PppoeController(SessionEventStore store, SessionFileLog fileLog, ILogger<PppoeController> logger) : ControllerBase
{
    [HttpPost("session")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> ReceiveSession([FromBody] SessionEventRequest request)
    {
        if (!IPAddress.TryParse(request.IpAddress, out var address))
        {
            ModelState.AddModelError(nameof(request.IpAddress), "Invalid IP address.");
            return ValidationProblem(ModelState);
        }
        var source = request.Source.Trim();
        if (source.Length == 0)
        {
            ModelState.AddModelError(nameof(request.Source), "Source (router identity) is required.");
            return ValidationProblem(ModelState);
        }
        var utc = DateTime.UtcNow;
        var ip = address.ToString();
        var mac = request.MacAddress.ToUpperInvariant();
        var status = request.Status.ToUpperInvariant();
        long? eventId = null;
        try
        {
            // Finish accepted writes even if the sender disconnects.
            eventId = await store.InsertAsync(request, source, ip, mac, status, utc, CancellationToken.None);
            await fileLog.AppendAsync(utc, new { eventId, source, request.SessionId, request.PppoeUser, ipAddress = ip, macAddress = mac, status, receivedAtUtc = utc, databaseSaved = true });
            logger.LogInformation("PPPoE event {EventId} recorded from {Source} ({Status})", eventId, source, status);
            return Ok(new { success = true, eventId, source, request.SessionId, request.PppoeUser, ipAddress = ip, macAddress = mac, status, receivedAtUtc = utc, databaseSaved = true, fileLogged = true });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "PPPoE recording failed; known event ID {EventId}", eventId);
            bool fallbackLogged = false;
            if (eventId is null)
            {
                try { await fileLog.AppendAsync(utc, new { source, request.SessionId, request.PppoeUser, ipAddress = ip, macAddress = mac, status, receivedAtUtc = utc, databaseSaved = (bool?)null, error = "Database write not confirmed" }); fallbackLogged = true; }
                catch (Exception logEx) { logger.LogError(logEx, "Fallback file logging failed"); }
            }
            return StatusCode(503, new { success = false, eventId, databaseSaved = eventId.HasValue ? true : (bool?)null, fileLogged = fallbackLogged, message = eventId.HasValue ? "Database saved; file logging failed. Do not blindly retry." : "Database write not confirmed; check logs before retrying." });
        }
    }
}
