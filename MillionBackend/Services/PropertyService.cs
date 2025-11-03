using AutoMapper;
using Microsoft.Extensions.Caching.Memory;
using MillionBackend.Dtos;
using MillionBackend.Models;
using MillionBackend.Repositories.Interfaces;
using MillionBackend.Services.Interfaces;

namespace MillionBackend.Services;

public class PropertyService : IPropertyService
{
    private readonly IPropertyRepository _propertyRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<PropertyService> _logger;
    private readonly IMemoryCache _cache;
    private const string PROPERTIES_LIST_CACHE_KEY = "properties_list";
    private readonly TimeSpan _cacheExpiration = TimeSpan.FromMinutes(5);

    public PropertyService(
        IPropertyRepository propertyRepository, 
        IMapper mapper, 
        ILogger<PropertyService> logger,
        IMemoryCache cache)
    {
        _propertyRepository = propertyRepository;
        _mapper = mapper;
        _logger = logger;
        _cache = cache;
    }

    public async Task<PagedResultDto<PropertyListDto>> GetAllPropertiesAsync(
        int page = 1, 
        int pageSize = 10,
        string? name = null, 
        string? address = null, 
        decimal? minPrice = null, 
        decimal? maxPrice = null)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;
        if (pageSize > 100) pageSize = 100;

        var propertiesTask = _propertyRepository.GetPagedAsync(page, pageSize, name, address, minPrice, maxPrice);
        var totalCountTask = _propertyRepository.GetCountAsync(name, address, minPrice, maxPrice);

        await Task.WhenAll(propertiesTask, totalCountTask);

        var properties = await propertiesTask;
        var totalCount = await totalCountTask;
        var propertyDtos = _mapper.Map<List<PropertyListDto>>(properties);
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

        return new PagedResultDto<PropertyListDto>
        {
            Items = propertyDtos,
            CurrentPage = page,
            PageSize = pageSize,
            TotalItems = totalCount,
            TotalPages = totalPages
        };
    }

    public async Task<PropertyDetailDto> GetPropertyByIdAsync(string id)
    {
        var cacheKey = $"property_{id}";
        
        if (_cache.TryGetValue(cacheKey, out PropertyDetailDto? cachedProperty))
        {
            return cachedProperty!;
        }

        var property = await _propertyRepository.GetByIdAsync(id);
        
        if (property == null)
        {
            throw new KeyNotFoundException($"Property with ID {id} not found");
        }

        var propertyDto = _mapper.Map<PropertyDetailDto>(property);
        _cache.Set(cacheKey, propertyDto, _cacheExpiration);

        return propertyDto;
    }

    public async Task<PropertyDetailDto> CreatePropertyAsync(CreatePropertyDto createPropertyDto)
    {
        var property = _mapper.Map<Property>(createPropertyDto);
        var createdProperty = await _propertyRepository.CreateAsync(property);
        
        _cache.Remove(PROPERTIES_LIST_CACHE_KEY);
        
        return _mapper.Map<PropertyDetailDto>(createdProperty);
    }

    public async Task<PropertyDetailDto> UpdatePropertyAsync(string id, UpdatePropertyDto updatePropertyDto)
    {
        var existingProperty = await _propertyRepository.GetByIdAsync(id);
        if (existingProperty == null)
        {
            throw new KeyNotFoundException($"Property with ID {id} not found");
        }

        var updatedProperty = _mapper.Map<Property>(updatePropertyDto);
        updatedProperty.IdProperty = id;
        updatedProperty.PropertyTraces = existingProperty.PropertyTraces;

        var success = await _propertyRepository.UpdateAsync(id, updatedProperty);
        
        if (!success)
        {
            throw new InvalidOperationException("Could not update property");
        }

        _cache.Remove($"property_{id}");
        _cache.Remove(PROPERTIES_LIST_CACHE_KEY);

        var property = await _propertyRepository.GetByIdAsync(id);
        return _mapper.Map<PropertyDetailDto>(property!);
    }

    public async Task<bool> DeletePropertyAsync(string id)
    {
        var success = await _propertyRepository.DeleteAsync(id);
        
        if (!success)
        {
            throw new KeyNotFoundException($"Property with ID {id} not found");
        }

        _cache.Remove($"property_{id}");
        _cache.Remove(PROPERTIES_LIST_CACHE_KEY);

        return true;
    }
}

