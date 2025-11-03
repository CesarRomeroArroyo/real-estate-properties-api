using MillionBackend.Models;

namespace MillionBackend.Repositories.Interfaces;

public interface IPropertyRepository
{
    Task<List<Property>> GetAllAsync(string? name = null, string? address = null, 
        decimal? minPrice = null, decimal? maxPrice = null);
    Task<List<Property>> GetPagedAsync(int page, int pageSize, string? name = null, 
        string? address = null, decimal? minPrice = null, decimal? maxPrice = null);
    Task<long> GetCountAsync(string? name = null, string? address = null, 
        decimal? minPrice = null, decimal? maxPrice = null);
    Task<Property?> GetByIdAsync(string id);
    Task<Property> CreateAsync(Property property);
    Task<bool> UpdateAsync(string id, Property property);
    Task<bool> DeleteAsync(string id);
}

