using CineSuggest.Models;
using CineSuggest.Services;
using Microsoft.EntityFrameworkCore;

namespace CineSuggest.Data;

public static class DbSeeder
{
    public static void Seed(AppDbContext db)
    {
        db.Database.EnsureCreated();

        // Upgrade older databases created before trailers existed
        db.Database.ExecuteSqlRaw("IF COL_LENGTH('Movies','TrailerId') IS NULL ALTER TABLE Movies ADD TrailerId nvarchar(20) NULL");

        bool newUsers = false;
        if (!db.Users.Any())
        {
            db.Users.AddRange(
                new User { FullName = "CineSuggest Admin", Email = "admin@cinesuggest.com", PasswordHash = PasswordService.Hash("Admin@123"), Role = "Admin" },
                new User { FullName = "Demo User", Email = "user@cinesuggest.com", PasswordHash = PasswordService.Hash("User@123"), Role = "User" });
            db.SaveChanges();
            newUsers = true;
        }

        MovieCatalog.Upsert(db);

        if (newUsers)
        {
            var demo = db.Users.First(u => u.Email == "user@cinesuggest.com");
            db.UserPreferences.AddRange(
                new UserPreference { UserId = demo.UserId, Genre = "Sci-Fi" },
                new UserPreference { UserId = demo.UserId, Genre = "Thriller" },
                new UserPreference { UserId = demo.UserId, Language = "English" },
                new UserPreference { UserId = demo.UserId, Language = "Hindi" });
            db.SaveChanges();
        }
    }
}
