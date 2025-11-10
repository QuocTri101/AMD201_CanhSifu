using UrlShortener.Api.Data;
using UrlShortener.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace UrlShortener.Api.Repositories;

public class UrlRepository : IUrlRepository
{
    private readonly AppDbContext _db;
    private readonly Random _rand = new();

    public UrlRepository(AppDbContext db) => _db = db;

    private string GenerateCode()
    {
        const string chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        return new string(Enumerable.Repeat(chars, 6).Select(s => s[_rand.Next(s.Length)]).ToArray());
    }

    public async Task<UrlEntity?> GetByCodeAsync(string code) =>
        await _db.Urls.FirstOrDefaultAsync(x => x.Code == code);

    public async Task<UrlEntity> CreateAsync(string originalUrl)
    {
        var code = GenerateCode();
        var entity = new UrlEntity
        {
            Code = code,
            OriginalUrl = originalUrl,
            CreatedAt = DateTime.UtcNow,
            ClickCount = 0
        };

        _db.Urls.Add(entity);
        await _db.SaveChangesAsync();
        return entity;
    }

    public async Task IncrementClickCountAsync(string code)
    {
        var url = await _db.Urls.FirstOrDefaultAsync(x => x.Code == code);
        if (url != null)
        {
            url.ClickCount++;
            await _db.SaveChangesAsync();
        }
    }

    public async Task<List<UrlEntity>> GetAllAsync()
    {
        return await _db.Urls
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();
    }

    // Delete implementation
    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _db.Urls.FindAsync(id);
        if (entity == null) return false;
        _db.Urls.Remove(entity);
        await _db.SaveChangesAsync();
        return true;
    }
}
