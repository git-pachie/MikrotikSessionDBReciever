using System.Data;
using Microsoft.Data.SqlClient;
using MikroTik.SessionAPI.Models;
namespace MikroTik.SessionAPI.Services;

public sealed class SessionEventStore(IConfiguration configuration)
{
    public async Task<long> InsertAsync(SessionEventRequest request, string source, string ip, string mac, string status, DateTime utc, CancellationToken ct)
    {
        await using var connection = new SqlConnection(configuration.GetConnectionString("SessionDatabase")
            ?? throw new InvalidOperationException("SessionDatabase connection string is missing."));
        await connection.OpenAsync(ct);
        await using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO dbo.PppoeSessionEvents (Source, SessionId, PppoeUser, IpAddress, MacAddress, Status, ReceivedAtUtc)
            OUTPUT INSERTED.EventId
            VALUES (@Source, @SessionId, @PppoeUser, @IpAddress, @MacAddress, @Status, @ReceivedAtUtc);
            """;
        command.Parameters.Add("@Source", SqlDbType.NVarChar, 128).Value = source;
        command.Parameters.Add("@SessionId", SqlDbType.NVarChar, 128).Value = request.SessionId;
        command.Parameters.Add("@PppoeUser", SqlDbType.NVarChar, 128).Value = request.PppoeUser;
        command.Parameters.Add("@IpAddress", SqlDbType.VarChar, 45).Value = ip;
        command.Parameters.Add("@MacAddress", SqlDbType.VarChar, 17).Value = mac;
        command.Parameters.Add("@Status", SqlDbType.VarChar, 4).Value = status;
        command.Parameters.Add("@ReceivedAtUtc", SqlDbType.DateTime2).Value = utc;
        return (long)(await command.ExecuteScalarAsync(ct) ?? throw new InvalidOperationException("No event ID returned."));
    }
}
