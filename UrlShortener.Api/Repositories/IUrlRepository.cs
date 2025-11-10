using UrlShortener.Api.Models;

namespace UrlShortener.Api.Repositories;

public interface IUrlRepository
{
    Task<UrlEntity?> GetByCodeAsync(string code);
    Task<UrlEntity> CreateAsync(string originalUrl);
    Task IncrementClickCountAsync(string code);

    // Get all history
    Task<List<UrlEntity>> GetAllAsync();

    // Delete by id (returns true if deleted)
    Task<bool> DeleteAsync(int id);
}
