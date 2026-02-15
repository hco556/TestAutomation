namespace Database.Configuration;

public class DatabaseSettings
{
    public string Provider { get; set; } = "SqlServer"; // SqlServer, PostgreSQL, MySQL
    public string ConnectionString { get; set; } = string.Empty;
    public int CommandTimeout { get; set; } = 30;
    public bool EnableLogging { get; set; } = true;
    public bool EnableRetry { get; set; } = true;
    public int MaxRetryAttempts { get; set; } = 3;
    public int RetryDelayMilliseconds { get; set; } = 1000;
}

public enum DatabaseProvider
{
    SqlServer,
    PostgreSQL,
    MySQL
}