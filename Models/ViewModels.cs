using System.ComponentModel.DataAnnotations;

namespace CineSuggest.Models;

public class RegisterVm
{
    [Required(ErrorMessage = "Enter your full name."), StringLength(100)]
    [Display(Name = "Full name")]
    public string FullName { get; set; }

    [Required(ErrorMessage = "Enter your email address."), EmailAddress(ErrorMessage = "Enter a valid email address."), StringLength(100)]
    public string Email { get; set; }

    [Required(ErrorMessage = "Choose a password."), StringLength(100, MinimumLength = 6, ErrorMessage = "Use at least 6 characters.")]
    [DataType(DataType.Password)]
    public string Password { get; set; }

    [Required(ErrorMessage = "Repeat your password.")]
    [Compare(nameof(Password), ErrorMessage = "The two passwords don't match.")]
    [DataType(DataType.Password)]
    [Display(Name = "Confirm password")]
    public string ConfirmPassword { get; set; }
}

public class LoginVm
{
    [Required(ErrorMessage = "Enter your email address."), EmailAddress(ErrorMessage = "Enter a valid email address.")]
    public string Email { get; set; }

    [Required(ErrorMessage = "Enter your password.")]
    [DataType(DataType.Password)]
    public string Password { get; set; }

    [Display(Name = "Keep me signed in")]
    public bool RememberMe { get; set; }
}

public class MovieFormVm
{
    public int MovieId { get; set; }

    [Required(ErrorMessage = "Enter the movie title."), StringLength(150)]
    public string Title { get; set; }

    [Required(ErrorMessage = "Add at least one genre."), StringLength(100)]
    public string Genre { get; set; }

    [Required(ErrorMessage = "Enter the language."), StringLength(50)]
    public string Language { get; set; }

    [Range(1888, 2100, ErrorMessage = "Enter a year between 1888 and 2100.")]
    [Display(Name = "Release year")]
    public int ReleaseYear { get; set; }

    [Required(ErrorMessage = "Write a short description."), StringLength(2000)]
    public string Description { get; set; }

    //[StringLength(500), Url(ErrorMessage = "Enter a full web address starting with https://")]
    [StringLength(500)]
    [Display(Name = "Poster URL (optional)")]
    public string PosterUrl { get; set; }

    [StringLength(200)]
    [Display(Name = "YouTube trailer link (optional)")]
    public string TrailerUrl { get; set; }

    public List<string> KnownGenres { get; set; } = new();
    public List<string> KnownLanguages { get; set; } = new();
}

public class RateRequest { public int Rating { get; set; } }
public class RateResult { public decimal Average { get; set; } public int Count { get; set; } }

public class MovieCardVm
{
    public Movie Movie { get; set; }
    public bool InWatchlist { get; set; }
    public int UserRating { get; set; }
    public int? Match { get; set; }
    public List<string> Reasons { get; set; } = new();
}

public class TasteVm
{
    public List<string> AllGenres { get; set; } = new();
    public List<string> AllLanguages { get; set; } = new();
    public HashSet<string> SelGenres { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    public HashSet<string> SelLanguages { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    public decimal MinRating { get; set; }
    public string Url { get; set; }
    public string Method { get; set; } = "get";
    public string Css { get; set; } = "taste-panel";
    public string Title { get; set; }
    public string Submit { get; set; } = "Show my picks";
    public bool ShowRating { get; set; } = true;
}

public class HomeVm
{
    public List<MovieCardVm> TopRated { get; set; } = new();
    public List<(string Name, int Count)> GenreTiles { get; set; } = new();
    public TasteVm Taste { get; set; }
    public int MovieCount { get; set; }
    public int LanguageCount { get; set; }
    public int GenreCount { get; set; }
}

public class BrowseVm
{
    public string Q { get; set; }
    public string Genre { get; set; }
    public string Language { get; set; }
    public int? Year { get; set; }
    public string Sort { get; set; }
    public List<string> Genres { get; set; } = new();
    public List<string> Languages { get; set; } = new();
    public List<int> Years { get; set; } = new();
    public List<MovieCardVm> Cards { get; set; } = new();
}

public class MovieDetailsVm
{
    public MovieCardVm Card { get; set; }
    public List<MovieCardVm> Similar { get; set; } = new();
}

public class RecommendVm
{
    public TasteVm Taste { get; set; }
    public List<MovieCardVm> Results { get; set; } = new();
    public bool Searched { get; set; }
    public bool UsingSaved { get; set; }
    public bool CanSave { get; set; }
    public List<string> Genres { get; set; } = new();
    public List<string> Languages { get; set; } = new();
}

public class DashboardVm
{
    public string Name { get; set; }
    public int RatedCount { get; set; }
    public int WatchlistCount { get; set; }
    public List<string> Genres { get; set; } = new();
    public List<string> Languages { get; set; } = new();
    public List<MovieCardVm> Picks { get; set; } = new();
    public List<MovieCardVm> Recent { get; set; } = new();
}

public class NamedCount { public string Name { get; set; } public int Count { get; set; } }

public class AdminDashVm
{
    public int Users { get; set; }
    public int Movies { get; set; }
    public int Ratings { get; set; }
    public int WatchlistItems { get; set; }
    public List<NamedCount> GenreBars { get; set; } = new();
    public List<Movie> TopRated { get; set; } = new();
    public List<NamedCount> MostSaved { get; set; } = new();
    public List<MovieRating> RecentRatings { get; set; } = new();
}

public class UserRow
{
    public int UserId { get; set; }
    public string FullName { get; set; }
    public string Email { get; set; }
    public string Role { get; set; }
    public DateTime CreatedAt { get; set; }
    public int Ratings { get; set; }
    public int Watchlist { get; set; }
}
