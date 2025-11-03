using MongoDB.Driver;
using MillionBackend.Models;

namespace MillionBackend.Config;

public class MongoDbIndexInitializer
{
    private readonly IMongoCollection<Property> _properties;
    private readonly ILogger<MongoDbIndexInitializer> _logger;

    public MongoDbIndexInitializer(
        IMongoCollection<Property> properties,
        ILogger<MongoDbIndexInitializer> logger)
    {
        _properties = properties;
        _logger = logger;
    }

    public async Task CreateIndexesAsync()
    {
        try
        {
            var indexKeys = Builders<Property>.IndexKeys;

            await _properties.Indexes.CreateOneAsync(
                new CreateIndexModel<Property>(
                    indexKeys.Ascending(p => p.Name),
                    new CreateIndexOptions { Name = "idx_name" }
                )
            );

            await _properties.Indexes.CreateOneAsync(
                new CreateIndexModel<Property>(
                    indexKeys.Ascending(p => p.Address),
                    new CreateIndexOptions { Name = "idx_address" }
                )
            );

            await _properties.Indexes.CreateOneAsync(
                new CreateIndexModel<Property>(
                    indexKeys.Ascending(p => p.Price),
                    new CreateIndexOptions { Name = "idx_price" }
                )
            );

            var codeIndexOptions = new CreateIndexModel<Property>(
                indexKeys.Ascending(p => p.CodeInternal),
                new CreateIndexOptions 
                { 
                    Name = "idx_code_unique",
                    Unique = true
                }
            );
            await _properties.Indexes.CreateOneAsync(codeIndexOptions);

            await _properties.Indexes.CreateOneAsync(
                new CreateIndexModel<Property>(
                    indexKeys.Ascending(p => p.IsDeleted),
                    new CreateIndexOptions { Name = "idx_is_deleted" }
                )
            );

            await _properties.Indexes.CreateOneAsync(
                new CreateIndexModel<Property>(
                    indexKeys.Descending(p => p.CreatedAt),
                    new CreateIndexOptions { Name = "idx_created_at" }
                )
            );

            _logger.LogInformation("MongoDB indexes created successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating MongoDB indexes");
        }
    }
}

