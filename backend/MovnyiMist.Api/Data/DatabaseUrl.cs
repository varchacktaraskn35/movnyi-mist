using Npgsql;

namespace MovnyiMist.Api.Data;

public static class DatabaseUrl
{
    /// <summary>Перетворює postgres://user:pass@host:port/db на рядок підключення Npgsql.</summary>
    public static string? ToNpgsql(string? url)
    {
        if (string.IsNullOrWhiteSpace(url)) return null;
        var uri = new Uri(url);
        var userInfo = uri.UserInfo.Split(':', 2);
        return new NpgsqlConnectionStringBuilder
        {
            Host = uri.Host,
            Port = uri.Port > 0 ? uri.Port : 5432,
            Database = uri.AbsolutePath.TrimStart('/'),
            Username = Uri.UnescapeDataString(userInfo[0]),
            Password = userInfo.Length > 1 ? Uri.UnescapeDataString(userInfo[1]) : null,
            SslMode = uri.Host is "localhost" or "db" ? SslMode.Disable : SslMode.Prefer
        }.ConnectionString;
    }
}
