using Core.Configuration;
using Core.Utilities;
using Database.Configuration;
using Database.Connection;
using Database.Repositories;
using System.Configuration;
using ConfigurationManager = Core.Configuration.ConfigurationManager;

namespace Database;

public class DatabaseManager
{
    private static readonly Lazy<DatabaseManager> _instance = new(() => new DatabaseManager());

    private readonly Configuration.DatabaseSettings _settings;
    private readonly DbConnectionFactory _connectionFactory;

    private UserRepository? _userRepository;
    private ProductRepository? _productRepository;

    public static DatabaseManager Instance => _instance.Value;

    private DatabaseManager()
    {
        // Load database settings from configuration
        var configManager = ConfigurationManager.Instance;
        _settings = configManager.GetSection<Configuration.DatabaseSettings>("DatabaseSettings");

        _connectionFactory = new DbConnectionFactory(_settings);

        Logger.Info("DatabaseManager initialized");
    }

    public UserRepository Users
    {
        get
        {
            _userRepository ??= new UserRepository(_settings);
            return _userRepository;
        }
    }

    public ProductRepository Products
    {
        get
        {
            _productRepository ??= new ProductRepository(_settings);
            return _productRepository;
        }
    }

    public bool TestConnection()
    {
        Logger.Info("Testing database connection...");
        var result = _connectionFactory.TestConnection();

        if (result)
        {
            Logger.Info("Database connection test successful");
        }
        else
        {
            Logger.Error("Database connection test failed");
        }

        return result;
    }

    public Configuration.DatabaseSettings GetSettings() => _settings;

    /// <summary>
    /// Creates a custom repository instance
    /// </summary>
    public T CreateRepository<T>(Configuration.DatabaseSettings? customSettings = null) where T : BaseRepository
    {
        var settings = customSettings ?? _settings;
        return (T)Activator.CreateInstance(typeof(T), settings)!;
    }
}