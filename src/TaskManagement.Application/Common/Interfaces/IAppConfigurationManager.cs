namespace TaskManagement.Application.Common.Interfaces;

/// <summary>
/// Singleton configuration manager for application settings
/// </summary>
public interface IAppConfigurationManager
{
    string GetConnectionString(string name);
    T GetSection<T>(string sectionName) where T : class, new();
    string GetValue(string key);
}
