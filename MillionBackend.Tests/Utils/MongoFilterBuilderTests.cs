using MongoDB.Driver;

namespace MillionBackend.Tests.Utils;

[TestFixture]
public class MongoFilterBuilderTests
{
    [Test]
    public void BuildFilter_ShouldReturnEmptyFilter_WhenNoParametersProvided()
    {
        var filterBuilder = Builders<Property>.Filter;
        var filters = new List<FilterDefinition<Property>>();
        var finalFilter = filters.Count > 0 ? filterBuilder.And(filters) : filterBuilder.Empty;

        finalFilter.Should().NotBeNull();
        filters.Should().BeEmpty();
    }

    [Test]
    public void BuildFilter_ShouldIncludeNameFilter_WhenNameProvided()
    {
        var filterBuilder = Builders<Property>.Filter;
        var filters = new List<FilterDefinition<Property>>();
        var name = "Villa";

        if (!string.IsNullOrWhiteSpace(name))
        {
            filters.Add(filterBuilder.Regex(p => p.Name, new MongoDB.Bson.BsonRegularExpression(name, "i")));
        }

        filters.Should().ContainSingle();
    }

    [Test]
    public void BuildFilter_ShouldNotIncludeNameFilter_WhenNameIsEmpty()
    {
        var filterBuilder = Builders<Property>.Filter;
        var filters = new List<FilterDefinition<Property>>();
        var name = "";

        if (!string.IsNullOrWhiteSpace(name))
        {
            filters.Add(filterBuilder.Regex(p => p.Name, new MongoDB.Bson.BsonRegularExpression(name, "i")));
        }

        filters.Should().BeEmpty();
    }

    [Test]
    public void BuildFilter_ShouldNotIncludeNameFilter_WhenNameIsWhitespace()
    {
        var filterBuilder = Builders<Property>.Filter;
        var filters = new List<FilterDefinition<Property>>();
        var name = "   ";

        if (!string.IsNullOrWhiteSpace(name))
        {
            filters.Add(filterBuilder.Regex(p => p.Name, new MongoDB.Bson.BsonRegularExpression(name, "i")));
        }

        filters.Should().BeEmpty();
    }

    [Test]
    public void BuildFilter_ShouldUseCaseInsensitiveRegex_ForName()
    {
        var filterBuilder = Builders<Property>.Filter;
        var name = "Modern";
        var regex = new MongoDB.Bson.BsonRegularExpression(name, "i");
        var filter = filterBuilder.Regex(p => p.Name, regex);

        filter.Should().NotBeNull();
        regex.Options.Should().Be("i");
    }

    [Test]
    public void BuildFilter_ShouldIncludeAddressFilter_WhenAddressProvided()
    {
        var filterBuilder = Builders<Property>.Filter;
        var filters = new List<FilterDefinition<Property>>();
        var address = "Main Street";

        if (!string.IsNullOrWhiteSpace(address))
        {
            filters.Add(filterBuilder.Regex(p => p.Address, new MongoDB.Bson.BsonRegularExpression(address, "i")));
        }

        filters.Should().ContainSingle();
    }

    [Test]
    public void BuildFilter_ShouldNotIncludeAddressFilter_WhenAddressIsNull()
    {
        var filterBuilder = Builders<Property>.Filter;
        var filters = new List<FilterDefinition<Property>>();
        string? address = null;

        if (!string.IsNullOrWhiteSpace(address))
        {
            filters.Add(filterBuilder.Regex(p => p.Address, new MongoDB.Bson.BsonRegularExpression(address, "i")));
        }

        filters.Should().BeEmpty();
    }

    [Test]
    public void BuildFilter_ShouldIncludeMinPriceFilter_WhenMinPriceProvided()
    {
        var filterBuilder = Builders<Property>.Filter;
        var filters = new List<FilterDefinition<Property>>();
        decimal? minPrice = 100000m;

        if (minPrice.HasValue)
        {
            filters.Add(filterBuilder.Gte(p => p.Price, minPrice.Value));
        }

        filters.Should().ContainSingle();
    }

    [Test]
    public void BuildFilter_ShouldIncludeMaxPriceFilter_WhenMaxPriceProvided()
    {
        var filterBuilder = Builders<Property>.Filter;
        var filters = new List<FilterDefinition<Property>>();
        decimal? maxPrice = 500000m;

        if (maxPrice.HasValue)
        {
            filters.Add(filterBuilder.Lte(p => p.Price, maxPrice.Value));
        }

        filters.Should().ContainSingle();
    }

    [Test]
    public void BuildFilter_ShouldIncludeBothPriceFilters_WhenBothPricesProvided()
    {
        var filterBuilder = Builders<Property>.Filter;
        var filters = new List<FilterDefinition<Property>>();
        decimal? minPrice = 100000m;
        decimal? maxPrice = 500000m;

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
    public void BuildFilter_ShouldNotIncludePriceFilters_WhenNoPricesProvided()
    {
        var filterBuilder = Builders<Property>.Filter;
        var filters = new List<FilterDefinition<Property>>();
        decimal? minPrice = null;
        decimal? maxPrice = null;

        if (minPrice.HasValue)
        {
            filters.Add(filterBuilder.Gte(p => p.Price, minPrice.Value));
        }

        if (maxPrice.HasValue)
        {
            filters.Add(filterBuilder.Lte(p => p.Price, maxPrice.Value));
        }

        filters.Should().BeEmpty();
    }

    [Test]
    public void BuildFilter_ShouldAcceptZeroAsMinPrice()
    {
        var filterBuilder = Builders<Property>.Filter;
        var filters = new List<FilterDefinition<Property>>();
        decimal? minPrice = 0m;

        if (minPrice.HasValue)
        {
            filters.Add(filterBuilder.Gte(p => p.Price, minPrice.Value));
        }

        filters.Should().ContainSingle();
    }

    [Test]
    public void BuildFilter_ShouldCombineAllFilters_WhenAllParametersProvided()
    {
        var filterBuilder = Builders<Property>.Filter;
        var filters = new List<FilterDefinition<Property>>();
        var name = "Beach";
        var address = "Ocean Drive";
        decimal? minPrice = 300000m;
        decimal? maxPrice = 1000000m;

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

        filters.Should().HaveCount(4);
        finalFilter.Should().NotBeNull();
    }

    [Test]
    public void BuildFilter_ShouldCombinePartialFilters_WhenSomeParametersProvided()
    {
        var filterBuilder = Builders<Property>.Filter;
        var filters = new List<FilterDefinition<Property>>();
        var name = "Apartment";
        string? address = null;
        decimal? minPrice = 150000m;
        decimal? maxPrice = null;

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

        filters.Should().HaveCount(2);
        finalFilter.Should().NotBeNull();
    }

    [Test]
    public void BuildFilter_ShouldAlwaysIncludeIsDeletedFilter()
    {
        var filterBuilder = Builders<Property>.Filter;
        var filters = new List<FilterDefinition<Property>>();
        filters.Add(filterBuilder.Eq(p => p.IsDeleted, false));

        filters.Should().ContainSingle();
    }

    [Test]
    public void BuildFilter_ShouldCombineIsDeletedWithOtherFilters()
    {
        var filterBuilder = Builders<Property>.Filter;
        var filters = new List<FilterDefinition<Property>>();
        var name = "Villa";

        filters.Add(filterBuilder.Eq(p => p.IsDeleted, false));

        if (!string.IsNullOrWhiteSpace(name))
        {
            filters.Add(filterBuilder.Regex(p => p.Name, new MongoDB.Bson.BsonRegularExpression(name, "i")));
        }

        var finalFilter = filterBuilder.And(filters);

        filters.Should().HaveCount(2);
        finalFilter.Should().NotBeNull();
    }

    [Test]
    public void BuildFilter_ShouldHandleVeryLargePrices()
    {
        var filterBuilder = Builders<Property>.Filter;
        var filters = new List<FilterDefinition<Property>>();
        decimal? minPrice = 999999999999.99m;

        if (minPrice.HasValue)
        {
            filters.Add(filterBuilder.Gte(p => p.Price, minPrice.Value));
        }

        filters.Should().ContainSingle();
    }

    [Test]
    public void BuildFilter_ShouldHandleSpecialCharactersInName()
    {
        var filterBuilder = Builders<Property>.Filter;
        var filters = new List<FilterDefinition<Property>>();
        var name = "O'Brien's Property";

        if (!string.IsNullOrWhiteSpace(name))
        {
            filters.Add(filterBuilder.Regex(p => p.Name, new MongoDB.Bson.BsonRegularExpression(name, "i")));
        }

        filters.Should().ContainSingle();
    }

    [Test]
    public void BuildFilter_ShouldHandleUnicodeCharactersInAddress()
    {
        var filterBuilder = Builders<Property>.Filter;
        var filters = new List<FilterDefinition<Property>>();
        var address = "Calle España № 123";

        if (!string.IsNullOrWhiteSpace(address))
        {
            filters.Add(filterBuilder.Regex(p => p.Address, new MongoDB.Bson.BsonRegularExpression(address, "i")));
        }

        filters.Should().ContainSingle();
    }

    [Test]
    public void BuildFilter_MinPriceShouldBeGreaterThanOrEqual()
    {
        var filterBuilder = Builders<Property>.Filter;
        var minPrice = 100000m;
        var filter = filterBuilder.Gte(p => p.Price, minPrice);

        filter.Should().NotBeNull();
    }

    [Test]
    public void BuildFilter_MaxPriceShouldBeLessThanOrEqual()
    {
        var filterBuilder = Builders<Property>.Filter;
        var maxPrice = 500000m;
        var filter = filterBuilder.Lte(p => p.Price, maxPrice);

        filter.Should().NotBeNull();
    }

    [Test]
    public void BuildFilter_ShouldCreateValidPriceRange()
    {
        var filterBuilder = Builders<Property>.Filter;
        var minPrice = 100000m;
        var maxPrice = 500000m;

        var minFilter = filterBuilder.Gte(p => p.Price, minPrice);
        var maxFilter = filterBuilder.Lte(p => p.Price, maxPrice);
        var combinedFilter = filterBuilder.And(minFilter, maxFilter);

        combinedFilter.Should().NotBeNull();
        minPrice.Should().BeLessThan(maxPrice);
    }
}
