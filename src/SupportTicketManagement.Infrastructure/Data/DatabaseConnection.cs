using Microsoft.Data.Sqlite;

namespace SupportTicketManagement.Infrastructure.Data;

public static class DatabaseConnection
{
    public static string ResolveSqliteConnectionString(string? connectionString, string contentRootPath)
    {
        var resolved = string.IsNullOrWhiteSpace(connectionString)
            ? "Data Source=supporttickets.db"
            : connectionString;

        var builder = new SqliteConnectionStringBuilder(resolved);
        if (!Path.IsPathRooted(builder.DataSource))
        {
            builder.DataSource = Path.Combine(contentRootPath, builder.DataSource);
        }

        return builder.ConnectionString;
    }
}
