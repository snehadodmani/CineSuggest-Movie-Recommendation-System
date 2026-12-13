using CineSuggest.Data;
using CineSuggest.Models;
using Microsoft.EntityFrameworkCore;

namespace CineSuggest.Services;

/// <summary>
/// Content-based filtering.
/// Score = (Genre match x 40%) + (Language match x 30%) + (Rating score x 30%)
/// </summary>
public class RecommendationService
{
    private readonly AppDbContext _db;
    private readonly MovieService _movies;

    public RecommendationService(AppDbContext db, MovieService movies) { _db = db; _movies = movies; }

    public async Task<(List<string> Genres, List<string> Languages)> GetSavedPrefsAsync(int userId)
    {
        var prefs = await _db.UserPreferences.Where(p => p.UserId == userId).ToListAsync();
        return (prefs.Where(p => p.Genre != null).Select(p => p.Genre).ToList(),
                prefs.Where(p => p.Language != null).Select(p => p.Language).ToList());
    }

    public async Task<List<MovieCardVm>> RecommendAsync(ICollection<string> genres, ICollection<string> languages,
                                                         decimal minRating, int? userId, int take = 24)
    {
        var gset = genres.ToHashSet(StringComparer.OrdinalIgnoreCase);
        var lset = languages.ToHashSet(StringComparer.OrdinalIgnoreCase);
        bool hasG = gset.Count > 0, hasL = lset.Count > 0;

        var scored = new List<(Movie Movie, double Score, List<string> Reasons)>();

        foreach (var m in await _movies.AllAsync())
        {
            if (m.AverageRating < minRating) continue;

            var movieGenres = m.GenreList;
            var matchedGenres = movieGenres.Where(g => gset.Contains(g)).ToList();
            bool langHit = hasL && lset.Contains(m.Language);

            // A movie must match something the user asked for
            if (!(matchedGenres.Count > 0 || langHit)) continue;

            double genreMatch = !hasG ? 0.5
                : matchedGenres.Count == 0 ? 0
                : 0.6 + 0.4 * matchedGenres.Count / Math.Min(movieGenres.Count, gset.Count);
            double langMatch = !hasL ? 0.5 : langHit ? 1 : 0;
            double ratingScore = (double)m.AverageRating / 5.0;

            double score = (genreMatch * 0.40 + langMatch * 0.30 + ratingScore * 0.30) * 100;

            var reasons = new List<string>();
            if (matchedGenres.Count > 0) reasons.Add(string.Join(" + ", matchedGenres));
            if (langHit) reasons.Add(m.Language);
            scored.Add((m, score, reasons));
        }

        var top = scored.OrderByDescending(s => s.Score).ThenByDescending(s => s.Movie.AverageRating).Take(take).ToList();
        var cards = await _movies.BuildCardsAsync(top.Select(t => t.Movie), userId);

        // BuildCardsAsync keeps order, so we can zip scores back on
        for (int i = 0; i < cards.Count; i++)
        {
            cards[i].Match = (int)Math.Round(top[i].Score);
            cards[i].Reasons = top[i].Reasons;
        }
        return cards;
    }
}
