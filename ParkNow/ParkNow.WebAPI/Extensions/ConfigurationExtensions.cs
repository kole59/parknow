using Microsoft.Data.SqlClient;

namespace ParkNow.WebAPI.Extensions;

public static class ConfigurationExtensions
{
    /// <summary>
    /// Builds the SQL Server connection string from the DB_* values in .env,
    /// so host and port can be overridden by docker-compose without duplicating the rest.
    /// </summary>
    public static string GetSqlConnectionString(this IConfiguration configuration)
    {
        var builder = new SqlConnectionStringBuilder
        {
            DataSource = $"{configuration.GetRequired("DB_HOST")},{configuration.GetRequired("DB_PORT")}",
            InitialCatalog = configuration.GetRequired("DB_NAME"),
            UserID = configuration.GetRequired("DB_USER"),
            Password = configuration.GetRequired("SQL_SA_PASSWORD"),
            TrustServerCertificate = true
        };

        return builder.ConnectionString;
    }

    public static string GetRequired(this IConfiguration configuration, string key)
    {
        var value = configuration[key];
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidOperationException($"Configuration value '{key}' is missing. Check the .env file.");
        }

        return value;
    }
}
