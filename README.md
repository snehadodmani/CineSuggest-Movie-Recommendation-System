# CineSuggest – Smart Movie Recommendation System
ASP.NET Core MVC (.NET 8) + Entity Framework Core + SQL Server LocalDB

## Run it (Visual Studio 2022)
1. Install the **ASP.NET and web development** workload (includes SQL Server LocalDB and .NET 8).
2. Open `CineSuggest.sln`, press **F5**. NuGet restores automatically.
3. On first run the database `CineSuggestDb` is created in LocalDB and seeded with 49 films in 9 languages (Marathi, Hindi, English, Tamil, Telugu, Malayalam, Korean, Japanese, Spanish, French).
   To use full SQL Server instead, edit `ConnectionStrings:DefaultConnection` in `appsettings.json`.
4. The page fonts, Bootstrap and icons load from CDNs, so you need an internet connection.

## Demo accounts
| Role  | Email                    | Password  |
|-------|--------------------------|-----------|
| Admin | admin@cinesuggest.com    | Admin@123 |
| User  | user@cinesuggest.com     | User@123  |

## What is where
- `Controllers/` Home, Account, Movies, Recommendations, Watchlist, Admin, MoviesApi (REST)
- `Services/RecommendationService.cs` score = Genre 40% + Language 30% + Rating 30%
- `Data/` DbContext (5 tables from the report) and seeder
- `Views/` Razor views; `wwwroot/css/site.css`, `wwwroot/js/site.js`

## REST API
- GET `/api/movies?q=&genre=&language=&year=&sort=`
- GET `/api/movies/{id}`, GET `/api/genres`
- GET `/api/recommendations?minRating=` (signed in)
- POST `/api/movies/{id}/rate`, POST `/api/watchlist/{id}` (signed in, used by AJAX)

## Syllabus map (ASP.NET Core MVC side)
Models, Views, Controllers, Data Annotations, Routing (`/movie/5`), ViewBag/ViewData, TempData,
Session, Cookies (theme), Application State (`AppStats`), Cache (`IMemoryCache`), AJAX (live search,
rating, watchlist), EF Core CRUD, REST API, cookie authentication with PBKDF2 password hashing.

## Not included
ASP.NET Web Forms controls (Calendar, AdRotator, Master Pages, DataAdapter/DataSet) and WCF are
separate frameworks that cannot live inside an ASP.NET Core MVC project. As your report notes,
they need their own projects in the same solution.

## Trailers and posters
Each movie page has a Trailer section. Films with a YouTube id play inside the page; the rest show an
"Open on YouTube" button that searches for the official trailer. Admin > Movies > Edit lets you paste any YouTube
link or poster URL. Existing databases are upgraded automatically on startup (no need to delete the database).
