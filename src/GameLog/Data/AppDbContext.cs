using GameLog.Models;
using Microsoft.EntityFrameworkCore;

namespace GameLog.Data;

/// <summary>
/// Database session used to query and save the application's data.
/// </summary>
/// <param name="options">Database settings configured in Program.cs.</param>
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    /// <summary>
    /// Finished games stored in the "Games" table.
    /// </summary>
    public DbSet<Game> Games => Set<Game>();
}