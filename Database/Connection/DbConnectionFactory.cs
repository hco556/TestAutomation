using System.Data;
using Microsoft.Data.SqlClient;
using MySql.Data.MySqlClient;
using Npgsql;
using Database.Configuration;
using Core.Utilities;

namespace Database.Connection;

public class DbConnectionFactory
{
    private readonly DatabaseSettings _settings;

    public DbConnectionFactory(DatabaseSettings settings)
    {
        _settings = settings;
    }

    public IDbConnection CreateConnection()
    {
        IDbConnection connection = _settings.Provider.ToLower() switch
        {
            "sqlserver" => new SqlConnection(_settings.ConnectionString),
            "postgresql" => new NpgsqlConnection(_settings.ConnectionString),
            "mysql" => new MySqlConnection(_settings.ConnectionString),
            _ => throw new NotSupportedException($"Database provider '{_settings.Provider}' is not supported")
        };

        if (_settings.EnableLogging)
        {
            Logger.Debug($"Creating {_settings.Provider} database connection");
        }

        return connection;
    }

    public IDbConnection CreateOpenConnection()
    {
        var connection = CreateConnection();

        if (_settings.EnableRetry)
        {
            OpenConnectionWithRetry(connection);
        }
        else
        {
            connection.Open();
        }

        return connection;
    }

    private void OpenConnectionWithRetry(IDbConnection connection)
    {
        int attempts = 0;

        while (attempts < _settings.MaxRetryAttempts)
        {
            try
            {
                connection.Open();

                if (_settings.EnableLogging)
                {
                    Logger.Info($"Database connection opened successfully");
                }

                return;
            }
            catch (Exception ex)
            {
                attempts++;

                if (attempts >= _settings.MaxRetryAttempts)
                {
                    Logger.Error($"Failed to open database connection after {attempts} attempts: {ex.Message}");
                    throw;
                }

                Logger.Warning($"Failed to open connection (attempt {attempts}/{_settings.MaxRetryAttempts}): {ex.Message}");
                Thread.Sleep(_settings.RetryDelayMilliseconds);
            }
        }
    }

    public bool TestConnection()
    {
        try
        {
            using var connection = CreateOpenConnection();
            return connection.State == ConnectionState.Open;
        }
        catch (Exception ex)
        {
            Logger.Error($"Connection test failed: {ex.Message}");
            return false;
        }
    }
}