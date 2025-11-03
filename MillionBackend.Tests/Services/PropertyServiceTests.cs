using AutoMapper;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using MillionBackend.Repositories.Interfaces;
using MillionBackend.Services;

namespace MillionBackend.Tests.Services;

[TestFixture]
public class PropertyServiceTests
{
    private Mock<IPropertyRepository> _mockRepository;
    private Mock<IMapper> _mockMapper;
    private Mock<ILogger<PropertyService>> _mockLogger;
    private Mock<IMemoryCache> _mockCache;
    private PropertyService _propertyService;

    [SetUp]
    public void Setup()
    {
        _mockRepository = new Mock<IPropertyRepository>();
        _mockMapper = new Mock<IMapper>();
        _mockLogger = new Mock<ILogger<PropertyService>>();
        _mockCache = new Mock<IMemoryCache>();
        
        _propertyService = new PropertyService(
            _mockRepository.Object,
            _mockMapper.Object,
            _mockLogger.Object,
            _mockCache.Object
        );
    }

    [Test]
    public async Task GetAllPropertiesAsync_ShouldCallRepository_WhenInvoked()
    {
        var page = 1;
        var pageSize = 10;
        var mockProperties = new List<Property>
        {
            new Property { IdProperty = "1", Name = "House 1", Price = 100000 },
            new Property { IdProperty = "2", Name = "House 2", Price = 200000 }
        };

        _mockRepository.Setup(r => r.GetPagedAsync(page, pageSize, null, null, null, null)).ReturnsAsync(mockProperties);
        _mockRepository.Setup(r => r.GetCountAsync(null, null, null, null)).ReturnsAsync(2);
        _mockMapper.Setup(m => m.Map<List<PropertyListDto>>(It.IsAny<List<Property>>()))
            .Returns(new List<PropertyListDto>
            {
                new PropertyListDto { IdProperty = "1", Name = "House 1", Price = 100000 },
                new PropertyListDto { IdProperty = "2", Name = "House 2", Price = 200000 }
            });

        var result = await _propertyService.GetAllPropertiesAsync(page, pageSize);

        result.Should().NotBeNull();
        result.Items.Should().HaveCount(2);
        result.TotalItems.Should().Be(2);
        result.CurrentPage.Should().Be(page);
        result.PageSize.Should().Be(pageSize);
        _mockRepository.Verify(r => r.GetPagedAsync(page, pageSize, null, null, null, null), Times.Once);
        _mockRepository.Verify(r => r.GetCountAsync(null, null, null, null), Times.Once);
    }

    [Test]
    public async Task GetAllPropertiesAsync_ShouldFilterByName_WhenNameProvided()
    {
        var page = 1;
        var pageSize = 10;
        var nameFilter = "Modern";
        var mockProperties = new List<Property> { new Property { IdProperty = "1", Name = "Modern Villa", Price = 500000 } };

        _mockRepository.Setup(r => r.GetPagedAsync(page, pageSize, nameFilter, null, null, null)).ReturnsAsync(mockProperties);
        _mockRepository.Setup(r => r.GetCountAsync(nameFilter, null, null, null)).ReturnsAsync(1);
        _mockMapper.Setup(m => m.Map<List<PropertyListDto>>(It.IsAny<List<Property>>()))
            .Returns(new List<PropertyListDto> { new PropertyListDto { IdProperty = "1", Name = "Modern Villa", Price = 500000 } });

        var result = await _propertyService.GetAllPropertiesAsync(page, pageSize, nameFilter);

        result.Should().NotBeNull();
        result.Items.Should().HaveCount(1);
        result.Items.First().Name.Should().Be("Modern Villa");
        _mockRepository.Verify(r => r.GetPagedAsync(page, pageSize, nameFilter, null, null, null), Times.Once);
    }

    [Test]
    public async Task GetAllPropertiesAsync_ShouldNormalizePagination_WhenInvalidValuesProvided()
    {
        var invalidPage = -1;
        var invalidPageSize = 200;
        var expectedPage = 1;
        var expectedPageSize = 100;

        _mockRepository.Setup(r => r.GetPagedAsync(expectedPage, expectedPageSize, null, null, null, null)).ReturnsAsync(new List<Property>());
        _mockRepository.Setup(r => r.GetCountAsync(null, null, null, null)).ReturnsAsync(0);
        _mockMapper.Setup(m => m.Map<List<PropertyListDto>>(It.IsAny<List<Property>>())).Returns(new List<PropertyListDto>());

        var result = await _propertyService.GetAllPropertiesAsync(invalidPage, invalidPageSize);

        result.CurrentPage.Should().Be(expectedPage);
        result.PageSize.Should().Be(expectedPageSize);
        _mockRepository.Verify(r => r.GetPagedAsync(expectedPage, expectedPageSize, null, null, null, null), Times.Once);
    }

    [Test]
    public async Task GetPropertyByIdAsync_ShouldReturnProperty_WhenPropertyExists()
    {
        var propertyId = "507f1f77bcf86cd799439011";
        var mockProperty = new Property { IdProperty = propertyId, Name = "Beach House" };
        var mockDto = new PropertyDetailDto { IdProperty = propertyId, Name = "Beach House" };

        object? cachedValue = null;
        _mockCache.Setup(c => c.TryGetValue(It.IsAny<object>(), out cachedValue)).Returns(false);
        _mockRepository.Setup(r => r.GetByIdAsync(propertyId)).ReturnsAsync(mockProperty);
        _mockMapper.Setup(m => m.Map<PropertyDetailDto>(mockProperty)).Returns(mockDto);
        _mockCache.Setup(c => c.CreateEntry(It.IsAny<object>())).Returns(Mock.Of<ICacheEntry>());

        var result = await _propertyService.GetPropertyByIdAsync(propertyId);

        result.Should().NotBeNull();
        result.IdProperty.Should().Be(propertyId);
        result.Name.Should().Be("Beach House");
        _mockRepository.Verify(r => r.GetByIdAsync(propertyId), Times.Once);
    }

    [Test]
    public void GetPropertyByIdAsync_ShouldThrowKeyNotFoundException_WhenPropertyNotFound()
    {
        var propertyId = "507f1f77bcf86cd799439011";

        object? cachedValue = null;
        _mockCache.Setup(c => c.TryGetValue(It.IsAny<object>(), out cachedValue)).Returns(false);
        _mockRepository.Setup(r => r.GetByIdAsync(propertyId)).ReturnsAsync((Property?)null);

        var act = async () => await _propertyService.GetPropertyByIdAsync(propertyId);
        act.Should().ThrowAsync<KeyNotFoundException>().WithMessage($"Property with ID {propertyId} not found");
    }

    [Test]
    public async Task CreatePropertyAsync_ShouldCallRepository_WhenValidDtoProvided()
    {
        var createDto = new CreatePropertyDto
        {
            Name = "New Property",
            Address = "123 Main St",
            Price = 300000,
            Owner = new CreateOwnerDto { Name = "John Doe", Address = "456 Oak St" }
        };

        var mockProperty = new Property { Name = createDto.Name, Address = createDto.Address, Price = createDto.Price };
        var createdProperty = new Property
        {
            IdProperty = "507f1f77bcf86cd799439011",
            Name = createDto.Name,
            Address = createDto.Address,
            Price = createDto.Price,
            CreatedAt = DateTime.UtcNow,
            IsDeleted = false
        };
        var expectedDto = new PropertyDetailDto { IdProperty = createdProperty.IdProperty, Name = createdProperty.Name, Price = createdProperty.Price };

        _mockMapper.Setup(m => m.Map<Property>(createDto)).Returns(mockProperty);
        _mockRepository.Setup(r => r.CreateAsync(It.IsAny<Property>())).ReturnsAsync(createdProperty);
        _mockMapper.Setup(m => m.Map<PropertyDetailDto>(createdProperty)).Returns(expectedDto);

        var result = await _propertyService.CreatePropertyAsync(createDto);

        result.Should().NotBeNull();
        result.IdProperty.Should().Be(createdProperty.IdProperty);
        result.Name.Should().Be(createDto.Name);
        _mockRepository.Verify(r => r.CreateAsync(It.IsAny<Property>()), Times.Once);
        _mockCache.Verify(c => c.Remove(It.IsAny<object>()), Times.Once);
    }

    [Test]
    public async Task CreatePropertyAsync_ShouldMapDtoToEntity_BeforeCreation()
    {
        var createDto = new CreatePropertyDto { Name = "Test Property", Price = 100000, Owner = new CreateOwnerDto { Name = "Owner Name" } };
        var property = new Property();
        var createdProperty = new Property { IdProperty = "123" };

        _mockMapper.Setup(m => m.Map<Property>(createDto)).Returns(property);
        _mockRepository.Setup(r => r.CreateAsync(It.IsAny<Property>())).ReturnsAsync(createdProperty);
        _mockMapper.Setup(m => m.Map<PropertyDetailDto>(It.IsAny<Property>())).Returns(new PropertyDetailDto());

        await _propertyService.CreatePropertyAsync(createDto);

        _mockMapper.Verify(m => m.Map<Property>(createDto), Times.Once);
        _mockMapper.Verify(m => m.Map<PropertyDetailDto>(createdProperty), Times.Once);
    }

    [Test]
    public async Task UpdatePropertyAsync_ShouldUpdateProperty_WhenPropertyExists()
    {
        var propertyId = "507f1f77bcf86cd799439011";
        var updateDto = new UpdatePropertyDto { Name = "Updated Property", Address = "789 Updated St", Price = 400000, Owner = new UpdateOwnerDto { Name = "Jane Doe" } };
        var existingProperty = new Property { IdProperty = propertyId, Name = "Old Property", PropertyTraces = new List<PropertyTrace>() };
        var updatedProperty = new Property { IdProperty = propertyId, Name = updateDto.Name, Address = updateDto.Address, Price = updateDto.Price };
        var returnedProperty = new Property { IdProperty = propertyId, Name = updateDto.Name, UpdatedAt = DateTime.UtcNow };
        var expectedDto = new PropertyDetailDto { IdProperty = propertyId, Name = updateDto.Name };

        _mockRepository.Setup(r => r.GetByIdAsync(propertyId)).ReturnsAsync(existingProperty);
        _mockMapper.Setup(m => m.Map<Property>(updateDto)).Returns(updatedProperty);
        _mockRepository.Setup(r => r.UpdateAsync(propertyId, It.IsAny<Property>())).ReturnsAsync(true);
        _mockRepository.Setup(r => r.GetByIdAsync(propertyId)).ReturnsAsync(returnedProperty);
        _mockMapper.Setup(m => m.Map<PropertyDetailDto>(returnedProperty)).Returns(expectedDto);

        var result = await _propertyService.UpdatePropertyAsync(propertyId, updateDto);

        result.Should().NotBeNull();
        result.Name.Should().Be(updateDto.Name);
        _mockRepository.Verify(r => r.UpdateAsync(propertyId, It.Is<Property>(p => p.IdProperty == propertyId)), Times.Once);
        _mockCache.Verify(c => c.Remove(It.IsAny<object>()), Times.Exactly(2));
    }

    [Test]
    public void UpdatePropertyAsync_ShouldThrowKeyNotFoundException_WhenPropertyNotFound()
    {
        var propertyId = "507f1f77bcf86cd799439011";
        var updateDto = new UpdatePropertyDto { Name = "Updated" };

        _mockRepository.Setup(r => r.GetByIdAsync(propertyId)).ReturnsAsync((Property?)null);

        var act = async () => await _propertyService.UpdatePropertyAsync(propertyId, updateDto);
        act.Should().ThrowAsync<KeyNotFoundException>().WithMessage($"Property with ID {propertyId} not found");
    }

    [Test]
    public void UpdatePropertyAsync_ShouldThrowInvalidOperationException_WhenUpdateFails()
    {
        var propertyId = "507f1f77bcf86cd799439011";
        var updateDto = new UpdatePropertyDto { Name = "Updated" };
        var existingProperty = new Property { IdProperty = propertyId };

        _mockRepository.Setup(r => r.GetByIdAsync(propertyId)).ReturnsAsync(existingProperty);
        _mockMapper.Setup(m => m.Map<Property>(updateDto)).Returns(new Property());
        _mockRepository.Setup(r => r.UpdateAsync(propertyId, It.IsAny<Property>())).ReturnsAsync(false);

        var act = async () => await _propertyService.UpdatePropertyAsync(propertyId, updateDto);
        act.Should().ThrowAsync<InvalidOperationException>().WithMessage("Could not update property");
    }

    [Test]
    public async Task DeletePropertyAsync_ShouldReturnTrue_WhenPropertyDeleted()
    {
        var propertyId = "507f1f77bcf86cd799439011";

        _mockRepository.Setup(r => r.DeleteAsync(propertyId)).ReturnsAsync(true);

        var result = await _propertyService.DeletePropertyAsync(propertyId);

        result.Should().BeTrue();
        _mockRepository.Verify(r => r.DeleteAsync(propertyId), Times.Once);
        _mockCache.Verify(c => c.Remove(It.IsAny<object>()), Times.Exactly(2));
    }

    [Test]
    public void DeletePropertyAsync_ShouldThrowKeyNotFoundException_WhenPropertyNotFound()
    {
        var propertyId = "507f1f77bcf86cd799439011";

        _mockRepository.Setup(r => r.DeleteAsync(propertyId)).ReturnsAsync(false);

        var act = async () => await _propertyService.DeletePropertyAsync(propertyId);
        act.Should().ThrowAsync<KeyNotFoundException>().WithMessage($"Property with ID {propertyId} not found");
    }
}
