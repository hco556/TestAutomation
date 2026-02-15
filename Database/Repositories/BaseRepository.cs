using System.Data;
using Dapper;
using Database.Configuration;
using Database.Connection;
using Core.Utilities;

namespace Database.Repositories;

public abstract class BaseRepository
{
    protected readonly DbConnectionFactory ConnectionFactory;
    protected readonly DatabaseSettings Settings;

    protected BaseRepository(DatabaseSettings settings)
    {
        Settings = settings;
        ConnectionFactory = new DbConnectionFactory(settings);
    }

    protected async Task<IEnumerable<T>> QueryAsync<T>(string sql, object? parameters = null, IDbTransaction? transaction = null)
    {
        try
        {
            LogQuery(sql, parameters);

            using var connection = ConnectionFactory.CreateOpenConnection();
            var result = await connection.QueryAsync<T>(sql, parameters, transaction, commandTimeout: Settings.CommandTimeout);

            LogQuerySuccess(sql, result.Count());

            return result;
        }
        catch (Exception ex)
        {
            LogQueryError(sql, ex);
            throw;
        }
    }

    protected async Task<T?> QuerySingleOrDefaultAsync<T>(string sql, object? parameters = null, IDbTransaction? transaction = null)
    {
        try
        {
            LogQuery(sql, parameters);

            using var connection = ConnectionFactory.CreateOpenConnection();
            var result = await connection.QuerySingleOrDefaultAsync<T>(sql, parameters, transaction, commandTimeout: Settings.CommandTimeout);

            LogQuerySuccess(sql, result != null ? 1 : 0);

            return result;
        }
        catch (Exception ex)
        {
            LogQueryError(sql, ex);
            throw;
        }
    }

    protected async Task<T?> QueryFirstOrDefaultAsync<T>(string sql, object? parameters = null, IDbTransaction? transaction = null)
    {
        try
        {
            LogQuery(sql, parameters);

            using var connection = ConnectionFactory.CreateOpenConnection();
            var result = await connection.QueryFirstOrDefaultAsync<T>(sql, parameters, transaction, commandTimeout: Settings.CommandTimeout);

            LogQuerySuccess(sql, result != null ? 1 : 0);

            return result;
        }
        catch (Exception ex)
        {
            LogQueryError(sql, ex);
            throw;
        }
    }

    protected async Task<int> ExecuteAsync(string sql, object? parameters = null, IDbTransaction? transaction = null)
    {
        try
        {
            LogQuery(sql, parameters);

            using var connection = ConnectionFactory.CreateOpenConnection();
            var affectedRows = await connection.ExecuteAsync(sql, parameters, transaction, commandTimeout: Settings.CommandTimeout);

            LogQuerySuccess(sql, affectedRows);

            return affectedRows;
        }
        catch (Exception ex)
        {
            LogQueryError(sql, ex);
            throw;
        }
    }

    protected async Task<T?> ExecuteScalarAsync<T>(string sql, object? parameters = null, IDbTransaction? transaction = null)
    {
        try
        {
            LogQuery(sql, parameters);

            using var connection = ConnectionFactory.CreateOpenConnection();
            var result = await connection.ExecuteScalarAsync<T>(sql, parameters, transaction, commandTimeout: Settings.CommandTimeout);

            LogQuerySuccess(sql, 1);

            return result;
        }
        catch (Exception ex)
        {
            LogQueryError(sql, ex);
            throw;
        }
    }

    protected async Task<bool> ExecuteTransactionAsync(Func<IDbConnection, IDbTransaction, Task> action)
    {
        using var connection = ConnectionFactory.CreateOpenConnection();
        using var transaction = connection.BeginTransaction();

        try
        {
            await action(connection, transaction);
            transaction.Commit();

            if (Settings.EnableLogging)
            {
                Logger.Info("Transaction committed successfully");
            }

            return true;
        }
        catch (Exception ex)
        {
            transaction.Rollback();
            Logger.Error($"Transaction rolled back due to error: {ex.Message}");
            throw;
        }
    }

    protected IDbConnection GetConnection()
    {
        return ConnectionFactory.CreateOpenConnection();
    }

    #region Logging Helpers

    private void LogQuery(string sql, object? parameters)
    {
        if (!Settings.EnableLogging) return;

        Logger.Debug($"Executing query: {sql}");

        if (parameters != null)
        {
            Logger.Debug($"Parameters: {System.Text.Json.JsonSerializer.Serialize(parameters)}");
        }
    }

    private void LogQuerySuccess(string sql, int affectedRows)
    {
        if (!Settings.EnableLogging) return;

        Logger.Debug($"Query executed successfully. Affected/returned rows: {affectedRows}");
    }

    private void LogQueryError(string sql, Exception ex)
    {
        Logger.Error($"Query execution failed: {sql}");
        Logger.Error($"Error: {ex.Message}");
    }

    #endregion
}