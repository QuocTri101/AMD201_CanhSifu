using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using UrlShortener.Api.Models;

namespace UrlShortener.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<UrlEntity> Urls { get; set; }
}
