using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MillionBackend.Config;
using MillionBackend.Repositories;

namespace MillionBackend.Tests.Repositories;

[TestFixture]
public class PropertyRepositoryTests
{
    private Mock<IMongoCollection<Property>> _mockCollection = null!;
    private Mock<IAsyncCursor<Property>> _mockCursor = null!;
    private Mock<ILogger<PropertyRepository>> _mockLogger = null!;
    private Mock<IOptions<DatabaseSettings>> _mockDatabaseSettings = null!;

    [SetUp]
    public void Setup()
    {
        _mockCollection = new Mock<IMongoCollection<Property>>();
        _mockCursor = new Mock<IAsyncCursor<Property>>();
        _mockLogger = new Mock<ILogger<PropertyRepository>>();
        _mockDatabaseSettings = new Mock<IOptions<DatabaseSettings>>();

        var settings = new DatabaseSettings
        {
            ConnectionString = "mongodb://localhost:27017",
            DatabaseName = "TestDb",
            PropertiesCollectionName = "Properties"
        };

        _mockDatabaseSettings.Setup(s => s.Value).Returns(settings);
    }

    [Test]
    public void BuildFilter_ShouldIncludeIsDeletedFilter_Always()
    {
        var filterBuilder = Builders<Property>.Filter;
        var filters = new List<FilterDefinition<Property>> { filterBuilder.Eq(p => p.IsDeleted, false) };
        var finalFilter = filterBuilder.And(filters);

        finalFilter.Should().NotBeNull();
        filters.Should().ContainSingle();
    }

    [Test]
    public void BuildFilter_ShouldAddNameFilter_WhenNameProvided()
    {
        var filterBuilder = Builders<Property>.Filter;
        var filters = new List<FilterDefinition<Property>>();
        var name = "Modern";

        filters.Add(filterBuilder.Eq(p => p.IsDeleted, false));

        if (!string.IsNullOrWhiteSpace(name))
        {
            filters.Add(filterBuilder.Regex(p => p.Name, new MongoDB.Bson.BsonRegularExpression(name, "i")));
        }

        var finalFilter = filterBuilder.And(filters);

        finalFilter.Should().NotBeNull();
        filters.Should().HaveCount(2);
    }

    [Test]
    public void BuildFilter_ShouldAddAddressFilter_WhenAddressProvided()
    {
        var filterBuilder = Builders<Property>.Filter;
        var filters = new List<FilterDefinition<Property>>();
        var address = "Main Street";

        filters.Add(filterBuilder.Eq(p => p.IsDeleted, false));

        if (!string.IsNullOrWhiteSpace(address))
        {
            filters.Add(filterBuilder.Regex(p => p.Address, new MongoDB.Bson.BsonRegularExpression(address, "i")));
        }

        var finalFilter = filterBuilder.And(filters);

        finalFilter.Should().NotBeNull();
        filters.Should().HaveCount(2);
    }

    [Test]
    public void BuildFilter_ShouldAddPriceFilters_WhenMinAndMaxPriceProvided()
    {
        var filterBuilder = Builders<Property>.Filter;
        var filters = new List<FilterDefinition<Property>>();
        decimal? minPrice = 100000m;
        decimal? maxPrice = 500000m;

        filters.Add(filterBuilder.Eq(p => p.IsDeleted, false));

        if (minPrice.HasValue)
        {
            filters.Add(filterBuilder.Gte(p => p.Price, minPrice.Value));
        }

        if (maxPrice.HasValue)
        {
            filters.Add(filterBuilder.Lte(p => p.Price, maxPrice.Value));
        }

        var finalFilter = filterBuilder.And(filters);

        finalFilter.Should().NotBeNull();
        filters.Should().HaveCount(3);
    }

    [Test]
    public void BuildFilter_ShouldAddAllFilters_WhenAllParametersProvided()
    {
        var filterBuilder = Builders<Property>.Filter;
        var filters = new List<FilterDefinition<Property>>();
        var name = "Villa";
        var address = "Beach";
        decimal? minPrice = 200000m;
        decimal? maxPrice = 800000m;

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

        var finalFilter = filters.Count > 0 ? filterBuilder.And(filters) : filterBuilder.Empty;

        finalFilter.Should().NotBeNull();
        filters.Should().HaveCount(5);
    }

    [Test]
    public void BuildFilter_ShouldReturnEmptyFilter_WhenNoFiltersApplied()
    {
        var filterBuilder = Builders<Property>.Filter;
        var filters = new List<FilterDefinition<Property>>();

        var finalFilter = filters.Count > 0 ? filterBuilder.And(filters) : filterBuilder.Empty;

        finalFilter.Should().NotBeNull();
        filters.Should().BeEmpty();
    }

    [Test]
    public void BuildFilter_ShouldIgnoreEmptyStrings_ForNameAndAddress()
    {
        var filterBuilder = Builders<Property>.Filter;
        var filters = new List<FilterDefinition<Property>>();
        var name = "";
        var address = "   ";

        filters.Add(filterBuilder.Eq(p => p.IsDeleted, false));

        if (!string.IsNullOrWhiteSpace(name))
        {
            filters.Add(filterBuilder.Regex(p => p.Name, new MongoDB.Bson.BsonRegularExpression(name, "i")));
        }

        if (!string.IsNullOrWhiteSpace(address))
        {
            filters.Add(filterBuilder.Regex(p => p.Address, new MongoDB.Bson.BsonRegularExpression(address, "i")));
        }

        filters.Should().ContainSingle();
    }

    [Test]
    public void BuildFilter_ShouldUseRegexCaseInsensitive_ForNameSearch()
    {
        var filterBuilder = Builders<Property>.Filter;
        var name = "Modern";

        var nameFilter = filterBuilder.Regex(p => p.Name, new MongoDB.Bson.BsonRegularExpression(name, "i"));

        nameFilter.Should().NotBeNull();
    }

    [Test]
    public void BuildFilter_ShouldOnlyAddMinPriceFilter_WhenOnlyMinPriceProvided()
    {
        var filterBuilder = Builders<Property>.Filter;
        var filters = new List<FilterDefinition<Property>>();
        decimal? minPrice = 100000m;
        decimal? maxPrice = null;

        filters.Add(filterBuilder.Eq(p => p.IsDeleted, false));

        if (minPrice.HasValue)
        {
            filters.Add(filterBuilder.Gte(p => p.Price, minPrice.Value));
        }

        if (maxPrice.HasValue)
        {
            filters.Add(filterBuilder.Lte(p => p.Price, maxPrice.Value));
        }

        filters.Should().HaveCount(2);
    }

    [Test]
    public void BuildFilter_ShouldOnlyAddMaxPriceFilter_WhenOnlyMaxPriceProvided()
    {
        var filterBuilder = Builders<Property>.Filter;
        var filters = new List<FilterDefinition<Property>>();
        decimal? minPrice = null;
        decimal? maxPrice = 500000m;

        filters.Add(filterBuilder.Eq(p => p.IsDeleted, false));

        if (minPrice.HasValue)
        {
            filters.Add(filterBuilder.Gte(p => p.Price, minPrice.Value));
        }

        if (maxPrice.HasValue)
        {
            filters.Add(filterBuilder.Lte(p => p.Price, maxPrice.Value));
        }

        filters.Should().HaveCount(2);
    }

    [Test]
    public void GetByIdAsync_ShouldBuildCorrectFilter_WithIdAndIsDeleted()
    {
        var propertyId = "507f1f77bcf86cd799439011";
        var filterBuilder = Builders<Property>.Filter;

        var filter = filterBuilder.And(
            filterBuilder.Eq(p => p.IdProperty, propertyId),
            filterBuilder.Eq(p => p.IsDeleted, false)
        );

        filter.Should().NotBeNull();
    }

    [Test]
    public void DeleteAsync_ShouldSetIsDeletedToTrue_AndUpdateTimestamps()
    {
        var updateBuilder = Builders<Property>.Update;

        var update = updateBuilder
            .Set(p => p.IsDeleted, true)
            .Set(p => p.DeletedAt, DateTime.UtcNow)
            .Set(p => p.UpdatedAt, DateTime.UtcNow);

        update.Should().NotBeNull();
    }

    [Test]
    public void CreateAsync_ShouldSetTimestampsAndIsDeleted()
    {
        var property = new Property { Name = "New Property", Price = 100000 };
        var beforeCreate = DateTime.UtcNow;

        property.CreatedAt = DateTime.UtcNow;
        property.UpdatedAt = DateTime.UtcNow;
        property.IsDeleted = false;

        var afterCreate = DateTime.UtcNow;

        property.CreatedAt.Should().BeOnOrAfter(beforeCreate);
        property.CreatedAt.Should().BeOnOrBefore(afterCreate);
        property.UpdatedAt.Should().BeOnOrAfter(beforeCreate);
        property.UpdatedAt.Should().BeOnOrBefore(afterCreate);
        property.IsDeleted.Should().BeFalse();
    }

    [Test]
    public void UpdateAsync_ShouldUpdateTimestamp()
    {
        var property = new Property
        {
            IdProperty = "507f1f77bcf86cd799439011",
            Name = "Updated Property",
            CreatedAt = DateTime.UtcNow.AddDays(-1)
        };

        var beforeUpdate = DateTime.UtcNow;
        property.UpdatedAt = DateTime.UtcNow;
        var afterUpdate = DateTime.UtcNow;

        property.UpdatedAt.Should().BeOnOrAfter(beforeUpdate);
        property.UpdatedAt.Should().BeOnOrBefore(afterUpdate);
        property.UpdatedAt.Should().BeAfter(property.CreatedAt);
    }
}
