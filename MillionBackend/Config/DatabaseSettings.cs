namespace MillionBackend.Config;

/// <summary>
/// MongoDB connection configuration
/// </summary>
public class DatabaseSettings
{
    public string ConnectionString { get; set; } = string.Empty;
    public string DatabaseName { get; set; } = string.Empty;
    public string PropertiesCollectionName { get; set; } = string.Empty;
}

