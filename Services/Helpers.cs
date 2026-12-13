using System.Security.Claims;
using CineSuggest.Models;

namespace CineSuggest.Services;

/// <summary>Application State: one value shared by every visitor while the app runs.</summary>
public class AppStats
{
    private int _visits;
    public int Visits => _visits;
    public int Hit() => Interlocked.Increment(ref _visits);
    public DateTime StartedAt { get; } = DateTime.Now;
}

public static class UiExt
{
    public static int? UserId(this ClaimsPrincipal user)
    {
        var v = user.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(v, out var id) ? id : null;
    }

    /// <summary>Stable hue (0-359) from any text, so posters and tiles keep their colour.</summary>
    public static int Hue(string text)
    {
        int h = 7;
        foreach (var c in text ?? "") h = (h * 31 + c) % 360;
        return h;
    }

    /// <summary>Generated poster artwork used when a movie has no poster image.</summary>
    public static string PosterBg(this Movie m)
    {
        int h = Hue(m.Title);
        int h2 = (h + 45) % 360;
        return $"background:linear-gradient(160deg,hsl({h},58%,36%),hsl({h2},62%,12%))";
    }
}
