using Microsoft.EntityFrameworkCore;
using SeoSearchEngine.API.Models;

namespace SeoSearchEngine.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Website> Websites { get; set; }
}