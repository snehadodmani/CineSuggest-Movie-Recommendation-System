using CineSuggest.Models;
using Microsoft.EntityFrameworkCore;

namespace CineSuggest.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Movie> Movies => Set<Movie>();
    public DbSet<UserPreference> UserPreferences => Set<UserPreference>();
    public DbSet<MovieRating> MovieRatings => Set<MovieRating>();
    public DbSet<WatchlistItem> Watchlist => Set<WatchlistItem>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<User>().HasIndex(u => u.Email).IsUnique();
        b.Entity<Movie>().Property(m => m.AverageRating).HasPrecision(3, 2);
        b.Entity<MovieRating>().HasIndex(r => new { r.UserId, r.MovieId }).IsUnique();
        b.Entity<WatchlistItem>().HasIndex(w => new { w.UserId, w.MovieId }).IsUnique();
    }
}
