using CineSuggest.Data;
using CineSuggest.Models;
using CineSuggest.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CineSuggest.Controllers;

/// <summary>REST API: GET /api/movies, /api/movies/5, /api/genres, /api/recommendations</summary>
[ApiController]
[Route("api")]
[IgnoreAntiforgeryToken]
public class MoviesApiController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly MovieService _movies;
    private readonly RecommendationService _rec;
    public MoviesApiController(AppDbContext db, MovieService movies, RecommendationService rec)
    { _db = db; _movies = movies; _rec = rec; }

    private static object Dto(Movie m) => new
    {
        m.MovieId, m.Title, genres = m.GenreList, m.Language, m.ReleaseYear,
        m.Description, m.PosterUrl, m.TrailerId, m.AverageRating, m.RatingCount
    };

    [HttpGet("movies")]
    public async Task<IActionResult> Search(string q, string genre, string language, int? year, string sort = "rating")
    {
        var list = await _movies.SearchAsync(q, genre, language, year, sort);
        return Ok(list.Select(Dto));
    }

    [HttpGet("movies/{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var m = (await _movies.AllAsync()).FirstOrDefault(x => x.MovieId == id);
        return m == null ? NotFound(new { error = "Movie not found" }) : Ok(Dto(m));
    }

    [HttpGet("genres")]
    public async Task<IActionResult> Genres() => Ok(await _movies.GenresAsync());

    [Authorize, HttpGet("recommendations")]
    public async Task<IActionResult> Recommendations(decimal minRating = 0)
    {
        var uid = User.UserId().Value;
        var (g, l) = await _rec.GetSavedPrefsAsync(uid);
        var cards = await _rec.RecommendAsync(g, l, minRating, uid, 20);
        return Ok(cards.Select(c => new { match = c.Match, reasons = c.Reasons, movie = Dto(c.Movie) }));
    }

    [Authorize, HttpPost("movies/{id:int}/rate")]
    public async Task<IActionResult> Rate(int id, [FromBody] RateRequest req)
    {
        if (req == null || req.Rating < 1 || req.Rating > 5) return BadRequest(new { error = "Rating must be 1 to 5." });
        var result = await _movies.RateAsync(User.UserId().Value, id, req.Rating);
        if (result == null) return NotFound(new { error = "Movie not found" });
        return Ok(new { rating = req.Rating, average = result.Average, count = result.Count });
    }

    [Authorize, HttpGet("watchlist")]
    public async Task<IActionResult> Watchlist()
    {
        var uid = User.UserId().Value;
        var ids = await _db.Watchlist.Where(w => w.UserId == uid)
            .OrderByDescending(w => w.AddedDate).Select(w => w.MovieId).ToListAsync();
        var movies = await _movies.AllAsync();
        return Ok(ids.Select(id => movies.FirstOrDefault(m => m.MovieId == id))
            .Where(m => m != null).Select(Dto));
    }

    [Authorize, HttpPost("watchlist/{id:int}")]
    public async Task<IActionResult> ToggleWatchlist(int id)
    {
        var uid = User.UserId().Value;
        var item = await _db.Watchlist.FirstOrDefaultAsync(w => w.UserId == uid && w.MovieId == id);
        bool inList;
        if (item != null) { _db.Watchlist.Remove(item); inList = false; }
        else
        {
            if (!await _db.Movies.AnyAsync(m => m.MovieId == id)) return NotFound(new { error = "Movie not found" });
            _db.Watchlist.Add(new WatchlistItem { UserId = uid, MovieId = id });
            inList = true;
        }
        await _db.SaveChangesAsync();
        return Ok(new { inList });
    }
}
