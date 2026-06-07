using Microsoft.EntityFrameworkCore;
using FinGuard.Api.Models;

namespace FinGuard.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // This creates the "UserProfiles" table in your DB
    public DbSet<UserProfile> UserProfiles { get; set; }
}