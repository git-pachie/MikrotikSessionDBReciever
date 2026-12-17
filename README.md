# Visual Studio quick start

1. Open MikroTik.SessionAPI.sln in Visual Studio 2022 17.12 or later with ASP.NET and web development workload and .NET 9 SDK installed.
2. Execute MikroTik.SessionAPI/Database/Install.sql in SQL Server Management Studio.
3. Set ConnectionStrings:SessionDatabase in appsettings.json. Use Windows authentication or environment variables for credentials. If using a local self-signed SQL certificate, TrustServerCertificate=True is a development-only option.
4. Restore NuGet packages, choose the http profile, and press F5. Swagger opens at http://localhost:5080/swagger.
5. POST a sample from MikroTik.SessionAPI.http or Swagger. Verify the SQL row and Logs/pppoe-YYYYMMDD.log in the project content root (UTC date).
6. For IIS and standalone publishing see MikroTik.SessionAPI/README.md.

Visual Studio launch uses localhost only for safe local testing. For router access, configure a suitable IIS binding or Kestrel URL and restrict firewall access to trusted router addresses. No API authentication is implemented. SQL and file writes are not atomic; duplicate prevention is not implemented.

## API

`POST /api/pppoe/session` records one PPPoE session event in SQL Server (`dbo.PppoeSessionEvents`) and appends it to `Logs/pppoe-YYYYMMDD.log`.

```json
{
  "source": "MikroTik-Core01",
  "sessionId": "5645645645645645",
  "pppoeUser": "testuser123",
  "ipAddress": "172.23.18.59",
  "macAddress": "EC:CE:79:5A:F3:CD",
  "status": "DOWN"
}
```

| Field | Rules |
| --- | --- |
| `source` | Required, max 128 characters. The MikroTik router identity (`/system identity get name`). |
| `sessionId`, `pppoeUser` | Required, max 128 characters. |
| `ipAddress` | Required, valid IPv4 or IPv6 address. |
| `macAddress` | Required, `AA:BB:CC:DD:EE:FF` format. Stored in upper case. |
| `status` | Required, `UP` or `DOWN`. |

Responses: `200` saved to SQL and the log file, `400` invalid input, `503` a write failed (the body says which one).

Existing databases: run `Database/Install.sql` again. It adds the nullable `Source` column and leaves existing rows unchanged.

## Configuration

- `ConnectionStrings:SessionDatabase`: SQL Server connection string. In production set it in the deployed `appsettings.json` or in the environment variable `ConnectionStrings__SessionDatabase`. Do not commit passwords.
- `SessionLog:Directory`: folder for log files, for example `"SessionLog": { "Directory": "C:\\temp\\MikrotikSessionLogs" }`. The app pool identity needs write access.
- `appsettings.Development.json` trusts the local SQL Server certificate. It applies only when running from Visual Studio and is excluded from publish output.

## Publish for IIS (Windows, 64-bit, self-contained)

1. Publish with the `IIS-SelfContained-Win64` profile in Visual Studio, or run `dotnet publish -p:PublishProfile=IIS-SelfContained-Win64`. Output goes to `MikroTik.SessionAPI/bin/Release/publish-iis-win64/`.
2. On the server, install the ASP.NET Core 9 Hosting Bundle after IIS is installed. A self-contained build still needs the IIS module the bundle installs.
3. Create an app pool with .NET CLR version set to No Managed Code, and a site that points at the copied folder.
4. When updating, stop the app pool, copy the new files, keep the server's `appsettings.json`, then start the pool.
5. Grant the app pool identity (`IIS APPPOOL\<pool name>`) write access to the log folder and INSERT and SELECT on `dbo.PppoeSessionEvents`.

The API has no authentication. Allow only the router addresses through the firewall.
