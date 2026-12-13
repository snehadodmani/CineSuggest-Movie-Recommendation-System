using CineSuggest.Data;
using CineSuggest.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace CineSuggest.Services;

public class MovieService
{
    private const string CacheKey = "all-movies";
    private readonly AppDbContext _db;
    private readonly IMemoryCache _cache;

    public MovieService(AppDbContext db, IMemoryCache cache) { _db = db; _cache = cache; }

    public async Task<List<Movie>> AllAsync() =>
        await _cache.GetOrCreateAsync(CacheKey, async e =>
        {
            e.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);
            return await _db.Movies.AsNoTracking().OrderBy(m => m.Title).ToListAsync();
        });

    public void Invalidate() => _cache.Remove(CacheKey);

    public async Task<List<string>> GenresAsync() =>
        (await AllAsync()).SelectMany(m => m.GenreList).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(x => x).ToList();

    public async Task<List<string>> LanguagesAsync() =>
        (await AllAsync()).Select(m => m.Language).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(x => x).ToList();

    public async Task<List<Movie>> SearchAsync(string q, string genre, string language, int? year, string sort)
    {
        IEnumerable<Movie> list = await AllAsync();
        if (!string.IsNullOrWhiteSpace(q))
            list = list.Where(m => m.Title.Contains(q.Trim(), StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(genre))
            list = list.Where(m => m.GenreList.Contains(genre, StringComparer.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(language))
            list = list.Where(m => m.Language.Equals(language, StringComparison.OrdinalIgnoreCase));
        if (year.HasValue)
            list = list.Where(m => m.ReleaseYear == year.Value);

        list = sort switch
        {
            "popular" => list.OrderByDescending(m => m.RatingCount).ThenByDescending(m => m.AverageRating),
            "year"    => list.OrderByDescending(m => m.ReleaseYear).ThenBy(m => m.Title),
            "title"   => list.OrderBy(m => m.Title),
            _         => list.OrderByDescending(m => m.AverageRating).ThenByDescending(m => m.RatingCount)
        };
        return list.ToList();
    }

    public async Task<List<MovieCardVm>> BuildCardsAsync(IEnumerable<Movie> movies, int? userId)
    {
        var watch = new HashSet<int>();
        var rated = new Dictionary<int, int>();
        if (userId.HasValue)
        {
            watch = (await _db.Watchlist.Where(w => w.UserId == userId).Select(w => w.MovieId).ToListAsync()).ToHashSet();
            rated = await _db.MovieRatings.Where(r => r.UserId == userId).ToDictionaryAsync(r => r.MovieId, r => r.Rating);
        }
        return movies.Select(m => new MovieCardVm
        {
            Movie = m,
            InWatchlist = watch.Contains(m.MovieId),
            UserRating = rated.TryGetValue(m.MovieId, out var v) ? v : 0
        }).ToList();
    }

    /// <summary>Saves a 1-5 rating and keeps the movie's average up to date.</summary>
    public async Task<RateResult> RateAsync(int userId, int movieId, int rating)
    {
        var movie = await _db.Movies.FindAsync(movieId);
        if (movie == null) return null;

        var existing = await _db.MovieRatings.FirstOrDefaultAsync(r => r.UserId == userId && r.MovieId == movieId);
        decimal sum = movie.AverageRating * movie.RatingCount;

        if (existing == null)
        {
            _db.MovieRatings.Add(new MovieRating { UserId = userId, MovieId = movieId, Rating = rating });
            movie.RatingCount++;
            sum += rating;
        }
        else
        {
            sum += rating - existing.Rating;
            existing.Rating = rating;
            existing.RatedOn = DateTime.UtcNow;
        }

        movie.AverageRating = movie.RatingCount == 0 ? 0 : Math.Round(sum / movie.RatingCount, 2);
        await _db.SaveChangesAsync();
        Invalidate();
        return new RateResult { Average = movie.AverageRating, Count = movie.RatingCount };
    }
}
