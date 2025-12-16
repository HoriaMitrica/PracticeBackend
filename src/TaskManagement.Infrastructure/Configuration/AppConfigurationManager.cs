using Microsoft.Extensions.Configuration;
using TaskManagement.Application.Common.Interfaces;

namespace TaskManagement.Infrastructure.Configuration;

/// <summary>
/// Singleton implementation of configuration manager (Thread-safe)
/// </summary>
public sealed class AppConfigurationManager : IAppConfigurationManager
{
    private static readonly Lazy<AppConfigurationManager> _instance = 
        new Lazy<AppConfigurationManager>(() => new AppConfigurationManager());
    
    private IConfiguration? _configuration;
    private readonly object _lock = new object();

    // Private constructor prevents external instantiation
    private AppConfigurationManager()
    {
    }

    public static AppConfigurationManager Instance => _instance.Value;

    public void Initialize(IConfiguration configuration)
    {
        lock (_lock)
        {
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        }
    }

    public string GetConnectionString(string name)
    {
        EnsureInitialized();
        return _configuration!.GetConnectionString(name) 
            ?? throw new InvalidOperationException($"Connection string '{name}' not found.");
    }

    public T GetSection<T>(string sectionName) where T : class, new()
    {
        EnsureInitialized();
        var section = new T();
        _configuration!.GetSection(sectionName).Bind(section);
        return section;
    }

    public string GetValue(string key)
    {
        EnsureInitialized();
        return _configuration![key] 
            ?? throw new InvalidOperationException($"Configuration value '{key}' not found.");
    }

    private void EnsureInitialized()
    {
        if (_configuration == null)
        {
            throw new InvalidOperationException("Configuration manager is not initialized. Call Initialize() first.");
        }
    }
}
