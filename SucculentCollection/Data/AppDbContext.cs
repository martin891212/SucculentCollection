using Microsoft.EntityFrameworkCore;
using SucculentCollection.Models;

namespace SucculentCollection.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Plant> Plants => Set<Plant>();
}