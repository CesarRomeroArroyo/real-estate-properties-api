using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MillionBackend.Config;
using MillionBackend.Models;
using MillionBackend.Repositories.Interfaces;

namespace MillionBackend.Repositories;

public class PropertyRepository : IPropertyRepository
{
    private readonly IMongoCollection<Property> _properties;
    private readonly ILogger<PropertyRepository> _logger;

    public PropertyRepository(IOptions<DatabaseSettings> databaseSettings, ILogger<PropertyRepository> logger)
    {
        var mongoClient = new MongoClient(databaseSettings.Value.ConnectionString);
        var mongoDatabase = mongoClient.GetDatabase(databaseSettings.Value.DatabaseName);
        _properties = mongoDatabase.GetCollection<Property>(databaseSettings.Value.PropertiesCollectionName);
        _logger = logger;
    }

    public async Task<List<Property>> GetAllAsync(string? name = null, string? address = null, 
        decimal? minPrice = null, decimal? maxPrice = null)
    {
        var finalFilter = BuildFilter(name, address, minPrice, maxPrice);
        return await _properties.Find(finalFilter).ToListAsync();
    }

    public async Task<List<Property>> GetPagedAsync(int page, int pageSize, string? name = null, 
        string? address = null, decimal? minPrice = null, decimal? maxPrice = null)
    {
        var finalFilter = BuildFilter(name, address, minPrice, maxPrice);
        var skip = (page - 1) * pageSize;

        return await _properties.Find(finalFilter)
            .Skip(skip)
            .Limit(pageSize)
            .ToListAsync();
    }

    public async Task<long> GetCountAsync(string? name = null, string? address = null, 
        decimal? minPrice = null, decimal? maxPrice = null)
    {
        var finalFilter = BuildFilter(name, address, minPrice, maxPrice);
        return await _properties.CountDocumentsAsync(finalFilter);
    }

    private FilterDefinition<Property> BuildFilter(string? name = null, string? address = null, 
        decimal? minPrice = null, decimal? maxPrice = null)
    {
        var filterBuilder = Builders<Property>.Filter;
        var filters = new List<FilterDefinition<Property>>();

        filters.Add(filterBuilder.Eq(p => p.IsDeleted, false));

        if (!string.IsNullOrWhiteSpace(name))
        {
            filters.Add(filterBuilder.Regex(p => p.Name, new MongoDB.Bson.BsonRegularExpression(name, "i")));
        }

        if (!string.IsNullOrWhiteSpace(address))
        {
            filters.Add(filterBuilder.Regex(p => p.Address, new MongoDB.Bson.BsonRegularExpression(address, "i")));
        }

        if (minPrice.HasValue)
        {
            filters.Add(filterBuilder.Gte(p => p.Price, minPrice.Value));
        }

        if (maxPrice.HasValue)
        {
            filters.Add(filterBuilder.Lte(p => p.Price, maxPrice.Value));
        }

        return filters.Count > 0 ? filterBuilder.And(filters) : filterBuilder.Empty;
    }

    public async Task<Property?> GetByIdAsync(string id)
    {
        var filterBuilder = Builders<Property>.Filter;
        var filter = filterBuilder.And(
            filterBuilder.Eq(p => p.IdProperty, id),
            filterBuilder.Eq(p => p.IsDeleted, false)
        );
        return await _properties.Find(filter).FirstOrDefaultAsync();
    }

    public async Task<Property> CreateAsync(Property property)
    {
        property.CreatedAt = DateTime.UtcNow;
        property.UpdatedAt = DateTime.UtcNow;
        property.IsDeleted = false;
        await _properties.InsertOneAsync(property);
        return property;
    }

    public async Task<bool> UpdateAsync(string id, Property property)
    {
        var filterBuilder = Builders<Property>.Filter;
        var filter = filterBuilder.And(
            filterBuilder.Eq(p => p.IdProperty, id),
            filterBuilder.Eq(p => p.IsDeleted, false)
        );
        property.IdProperty = id;
        property.UpdatedAt = DateTime.UtcNow;
        
        var result = await _properties.ReplaceOneAsync(filter, property);
        return result.MatchedCount > 0;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var filterBuilder = Builders<Property>.Filter;
        var filter = filterBuilder.And(
            filterBuilder.Eq(p => p.IdProperty, id),
            filterBuilder.Eq(p => p.IsDeleted, false)
        );
        
        var update = Builders<Property>.Update
            .Set(p => p.IsDeleted, true)
            .Set(p => p.DeletedAt, DateTime.UtcNow)
            .Set(p => p.UpdatedAt, DateTime.UtcNow);
        
        var result = await _properties.UpdateOneAsync(filter, update);
        return result.MatchedCount > 0;
    }
}

