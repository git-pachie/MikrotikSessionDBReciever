using System.Text.Json;
namespace MikroTik.SessionAPI.Services;

public sealed class SessionFileLog(IConfiguration configuration, IWebHostEnvironment environment)
{
    private readonly SemaphoreSlim gate = new(1, 1);
    public async Task AppendAsync(DateTime utc, object entry)
    {
        var folder = Path.GetFullPath(configuration["SessionLog:Directory"] ?? "Logs", environment.ContentRootPath);
        var line = JsonSerializer.Serialize(entry, new JsonSerializerOptions(JsonSerializerDefaults.Web));
        await gate.WaitAsync();
        try
        {
            Directory.CreateDirectory(folder);
            await File.AppendAllTextAsync(Path.Combine(folder, $"pppoe-{utc:yyyyMMdd}.log"), line + Environment.NewLine);
        }
        finally { gate.Release(); }
    }
}
