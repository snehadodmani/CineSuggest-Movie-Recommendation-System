using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CineSuggest.Models;

public class User
{
    public int UserId { get; set; }
    [Required, StringLength(100)] public string FullName { get; set; }
    [Required, StringLength(100)] public string Email { get; set; }
    [Required, StringLength(255)] public string PasswordHash { get; set; }
    [Required, StringLength(20)] public string Role { get; set; } = "User";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<UserPreference> Preferences { get; set; } = new();
    public List<MovieRating> Ratings { get; set; } = new();
    public List<WatchlistItem> Watchlist { get; set; } = new();
}

public class Movie
{
    public int MovieId { get; set; }
    [Required, StringLength(150)] public string Title { get; set; }
    [Required, StringLength(100)] public string Genre { get; set; }       // comma separated, e.g. "Sci-Fi, Action"
    [Required, StringLength(50)] public string Language { get; set; }
    public int ReleaseYear { get; set; }
    public string Description { get; set; }
    [StringLength(500)] public string PosterUrl { get; set; }
    [StringLength(20)] public string TrailerId { get; set; }   // YouTube video id
    public decimal AverageRating { get; set; }
    public int RatingCount { get; set; }

    [NotMapped]
    public List<string> GenreList =>
        (Genre ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();

    public List<MovieRating> Ratings { get; set; } = new();
    public List<WatchlistItem> WatchlistItems { get; set; } = new();
}

public class UserPreference
{
    [Key] public int PreferenceId { get; set; }
    public int UserId { get; set; }
    [StringLength(100)] public string Genre { get; set; }
    [StringLength(50)] public string Language { get; set; }
    public User User { get; set; }
}

public class MovieRating
{
    [Key] public int RatingId { get; set; }
    public int UserId { get; set; }
    public int MovieId { get; set; }
    [Range(1, 5)] public int Rating { get; set; }
    public DateTime RatedOn { get; set; } = DateTime.UtcNow;
    public User User { get; set; }
    public Movie Movie { get; set; }
}

public class WatchlistItem
{
    [Key] public int WatchlistId { get; set; }
    public int UserId { get; set; }
    public int MovieId { get; set; }
    public DateTime AddedDate { get; set; } = DateTime.UtcNow;
    public User User { get; set; }
    public Movie Movie { get; set; }
}
