using MillionBackend.Dtos;

namespace MillionBackend.Services.Interfaces;

public interface IPropertyService
{
    Task<PagedResultDto<PropertyListDto>> GetAllPropertiesAsync(int page = 1, int pageSize = 10,
        string? name = null, string? address = null, decimal? minPrice = null, decimal? maxPrice = null);
    Task<PropertyDetailDto> GetPropertyByIdAsync(string id);
    Task<PropertyDetailDto> CreatePropertyAsync(CreatePropertyDto createPropertyDto);
    Task<PropertyDetailDto> UpdatePropertyAsync(string id, UpdatePropertyDto updatePropertyDto);
    Task<bool> DeletePropertyAsync(string id);
}

