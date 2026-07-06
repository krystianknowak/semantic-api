using System;

namespace semantic_api.Configuration;

public class DatabaseSettings
{
    public string User { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string DbName { get; set; } = string.Empty;
    public string Port { get; set; } = string.Empty;
    public bool IsDocker { get; set; }

    public string ConnectionString =>
        $"Host={(IsDocker ? "postgres" : "localhost")};Port={Port};Database={DbName};Username={User};Password={Password};";

    public static DatabaseSettings LoadFromEnvironment()
    {
        return new DatabaseSettings
        {
            User = Environment.GetEnvironmentVariable("POSTGRES_USER") ?? string.Empty,
            Password = Environment.GetEnvironmentVariable("POSTGRES_PASSWORD") ?? string.Empty,
            DbName = Environment.GetEnvironmentVariable("POSTGRES_DB") ?? string.Empty,
            Port = Environment.GetEnvironmentVariable("POSTGRES_PORT") ?? string.Empty,
            IsDocker = Environment.GetEnvironmentVariable("DOTNET_RUNNING_IN_CONTAINER") == "true"
        };
    }
}
