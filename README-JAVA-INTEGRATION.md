# CineSuggest – ASP.NET Core + Java REST API Integration

This package contains:
1. The original CineSuggest ASP.NET Core MVC (.NET 8) website/API.
2. A separate Java 17 Swing desktop client that consumes the same REST API.

## Architecture

Java Swing client -> HTTP/JSON REST API -> ASP.NET Core MVC -> EF Core -> SQL Server LocalDB.

The Java application does not connect directly to SQL Server. It reads and updates data through the ASP.NET API.

## Included Java features

- API server URL configuration (default `https://localhost:7180`)
- Movie listing
- Movie title search
- Genre filtering
- Movie sorting
- Movie details
- Login/logout using the ASP.NET cookie authentication session
- Personalized recommendations (requires login and saved preferences)
- Submit a 1–5 star rating (requires login)
- Add/remove movies from watchlist (requires login)
- View watchlist (requires login)
- JSON parsing with Gson and Java 17 HttpClient
- Clear status/error messages

## Backend changes made for Java integration

- Added `POST /api/auth/login` and `POST /api/auth/logout` so the Java client can create/clear the existing ASP.NET cookie-authenticated session.
- Added `GET /api/watchlist` for retrieving the signed-in user's watchlist.
- API controller endpoints explicitly opt out of MVC antiforgery-token validation because the Java desktop client is not an HTML form. Authentication is still required for recommendations, ratings and watchlist endpoints.
- Existing website login and MVC pages are retained.

## Requirements

- Windows 10/11
- .NET 8 SDK
- SQL Server LocalDB (the ASP.NET app's configured database)
- Java JDK 17 or later
- Apache Maven 3.9+ (to build/run the Java client)
- Internet connection on first Maven build to download Gson and Maven plugins

## Start the ASP.NET backend

1. Open `CineSuggest/CineSuggest.sln` in Visual Studio 2022.
2. Build the solution.
3. Run the `CineSuggest` ASP.NET Core project.
4. The default launch URLs are:
   - `https://localhost:7180`
   - `http://localhost:5180`
5. On first successful start, the application creates/seeds `CineSuggestDb` as configured in `appsettings.json`.

The Java client defaults to `https://localhost:7180`. If Visual Studio displays a different port, enter that URL in the API server field and click Connect.

**Windows application-control note:** This source package does not disable or bypass Smart App Control / Code Integrity. If Windows blocks the ASP.NET application, the backend must first be allowed to run through an approved Windows security/developer policy or on a permitted development machine. The Java client alone cannot provide live movie data while the API server is stopped.

## Build and run Java client

1. Install JDK 17 and Maven.
2. Open a terminal in the `CineSuggestJava` folder.
3. Run:

   `mvn clean package`

4. Run the application:

   `mvn exec:java`

Or double-click `run-java.bat` after Maven is installed.

The shaded runnable JAR is created at:
`CineSuggestJava/target/cinesuggest-java-client-1.0.0.jar`

You can also run it with:
`java -jar target/cinesuggest-java-client-1.0.0.jar`

## Demo account

The original project README/demo data provides:
- User: `user@cinesuggest.com` / `User@123`
- Admin: `admin@cinesuggest.com` / `Admin@123`

Use the user account for recommendations, rating and watchlist. Change demo passwords before any real deployment.

## API endpoints used by Java

| Method | Endpoint | Access |
|---|---|---|
| GET | `/api/movies` | Public |
| GET | `/api/movies/{id}` | Public |
| GET | `/api/genres` | Public |
| POST | `/api/auth/login` | Public |
| POST | `/api/auth/logout` | Signed-in session |
| GET | `/api/recommendations` | Login required |
| POST | `/api/movies/{id}/rate` | Login required |
| GET | `/api/watchlist` | Login required |
| POST | `/api/watchlist/{id}` | Login required |

## Notes / limitations

- The Java client is a separate desktop client, not a replacement for the C# backend.
- Recommendations depend on saved user preferences in the existing website. If no preferences are saved, set them through the website's account preferences page first.
- HTTPS uses the local ASP.NET development certificate. If Java reports a TLS/certificate trust error, trust the ASP.NET development certificate on Windows (`dotnet dev-certs https --trust`) and restart the backend. Do not disable TLS validation in the Java source.
- The original project uses SQL Server LocalDB, normally available only on Windows.
