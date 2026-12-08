# ChessBackend

A modular monolith ASP.NET Core Web API (.NET 10) providing authentication, match history tracking, chess puzzle progression, and real-time SignalR multiplayer for a chess client application.

## Project Overview

ChessBackend is structured around four isolated feature modules—`Auth`, `Matches`, `Puzzles`, and `Multiplayer`—each organized into `Domain`, `Application`, `Infrastructure`, and `Presentation` layers. A central host project (`ChessBackend`) wires up dependency injection, JWT authentication, Swagger/OpenAPI documentation, PostgreSQL persistence via Entity Framework Core, and the SignalR hub endpoint.

## Key Features

- **Authentication (`ChessBackend.Modules.Auth`)**
  - User registration (`POST /api/auth/signup`) and login (`POST /api/auth/login`) backed by ASP.NET Core Identity with `Guid` keys and unique email enforcement.
  - Stateless JWT Bearer authentication with query-string token extraction (`access_token`) for SignalR connections on `/gameHub`.

- **Match History and Statistics (`ChessBackend.Modules.Matches`)**
  - Record completed matches (`POST /api/matches`) across `OfflineWithFriend`, `Online`, and `VS_AI` modes with `Win`, `Loss`, and `Draw` outcomes.
  - Retrieve paginated match history (`GET /api/matches/history` or `GET /api/matches/my-history`) and aggregated player statistics (`GET /api/matches/my-stats`).

- **Chess Puzzles (`ChessBackend.Modules.Puzzles`)**
  - Fetch a random unsolved puzzle (`GET /api/puzzles/random-unsolved`), list solved puzzles (`GET /api/puzzles/solved`), and mark puzzles as solved (`POST /api/puzzles/{puzzleId}/solve`).
  - Automatic startup seeding (`PuzzleSeeder`) via `CsvHelper` that imports up to 5,000 FEN/solution pairs from a local Lichess puzzle CSV when the puzzles table is empty.

- **Real-Time Multiplayer (`ChessBackend.Modules.Multiplayer`)**
  - SignalR hub exposed at `/gameHub` (`ChessHub`).
  - In-memory room lifecycle: create rooms with 6-character codes (`CreateRoom`), join rooms (`JoinRoom`, broadcasting `GameStarted`), relay moves (`SendMove` -> `ReceiveMove`), and notify opponents on disconnect (`PlayerDisconnected`).
  - Single active connection enforcement per user: connecting from a new device emits `ForceLogout` to the previous connection.

- **API Documentation**
  - Interactive Swagger UI at `/swagger` with JWT Bearer authorization support, plus OpenAPI document mapping in Development.

## Tech Stack

- **Runtime and Framework:** .NET 10 (`net10.0`), ASP.NET Core Web API
- **Real-Time Communication:** ASP.NET Core SignalR
- **Database:** PostgreSQL 16 (`postgres:16-alpine` via Docker Compose)
- **ORM and Data Access:** Entity Framework Core 10, `Npgsql.EntityFrameworkCore.PostgreSQL` (10.0.3)
- **Authentication:** ASP.NET Core Identity (`Microsoft.AspNetCore.Identity.EntityFrameworkCore`), `Microsoft.AspNetCore.Authentication.JwtBearer`
- **API Documentation:** `Swashbuckle.AspNetCore` (10.1.4), `Microsoft.AspNetCore.OpenApi`
- **CSV Parsing:** `CsvHelper` (33.1.0)

## Project Structure

```text
ChessBackend/
├── ChessBackend.slnx
├── docker-compose.yml
├── ChessBackend/                                # Host Web API project
│   ├── Program.cs
│   ├── appsettings.json
│   ├── appsettings.Development.json
│   ├── ChessBackend.csproj
│   └── Properties/
│       └── launchSettings.json
├── ChessBackend.Modules.Auth/                   # Identity and JWT authentication module
│   ├── AuthModuleExtensions.cs
│   ├── Application/
│   ├── Domain/
│   ├── Infrastructure/
│   └── Presentation/Controllers/AuthController.cs
├── ChessBackend.Modules.Matches/                # Match recording, history, and stats module
│   ├── MatchesModuleExtensions.cs
│   ├── Application/
│   ├── Domain/
│   ├── Infrastructure/
│   │   └── Persistence/Migrations/
│   └── Presentation/Controllers/MatchesController.cs
├── ChessBackend.Modules.Puzzles/                # Puzzle retrieval, tracking, and CSV seeder module
│   ├── PuzzlesModuleExtensions.cs
│   ├── Application/
│   ├── Domain/
│   ├── Infrastructure/
│   │   └── Persistence/PuzzleSeeder.cs
│   └── Presentation/Controllers/PuzzleController.cs
└── ChessBackend.Modules.Multiplayer/            # SignalR real-time multiplayer module
    ├── MultiplayerModuleExtensions.cs
    ├── Application/
    ├── Domain/
    ├── Infrastructure/
    └── Presentation/Hubs/ChessHub.cs
```

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Docker](https://www.docker.com/) and Docker Compose (or a local PostgreSQL 16 instance)
- Optional: EF Core CLI (`dotnet tool install --global dotnet-ef`) for managing database migrations

### Setup

1. **Clone the repository**

   ```bash
   git clone <repository-url>
   cd ChessBackend
   ```

2. **Start PostgreSQL**

   Use the included `docker-compose.yml` to launch PostgreSQL 16 on port `5432` with database `chessApp`:

   ```bash
   docker compose up -d
   ```

3. **Configure application settings**

   Review `ChessBackend/appsettings.json` and update `ConnectionStrings:DefaultConnection` and `JwtSettings:SecretKey` (must be at least 32 characters) as needed:

   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Host=localhost;Port=5432;Database=chessApp;Username=postgres;Password=YourStrongPassword123!"
     },
     "JwtSettings": {
       "SecretKey": "REPLACE_WITH_A_STRONG_256_BIT_SECRET_KEY_AT_LEAST_32_CHARS_LONG!",
       "Issuer": "ChessBackend",
       "Audience": "ChessWpfClient",
       "ExpiryMinutes": 1440
     }
   }
   ```

4. **Apply database migrations**

   The solution uses three EF Core contexts (`AuthDbContext`, `MatchesDbContext`, and `PuzzlesDbContext`). Apply existing migrations for `MatchesDbContext` (and generate/apply migrations for `AuthDbContext` and `PuzzlesDbContext` if initializing a fresh database):

   ```bash
   dotnet ef database update --project ChessBackend.Modules.Matches --startup-project ChessBackend --context MatchesDbContext
   ```

5. **Run the application**

   ```bash
   dotnet run --project ChessBackend
   ```

### Ports and Endpoints

| Service | URL / Port |
| --- | --- |
| API Base URL | `http://localhost:5000` |
| Swagger UI | `http://localhost:5000/swagger` |
| SignalR Hub | `http://localhost:5000/gameHub` |
| PostgreSQL | `localhost:5432` |

> **Note on Puzzle Seeding:** On startup, `PuzzleSeeder` checks if the `Puzzles` table is empty and reads from the path configured in `ChessBackend.Modules.Puzzles/Infrastructure/Persistence/PuzzleSeeder.cs`. If the CSV file is not present at that path, seeding is skipped without failing startup.

## License

No license file is currently included in this repository. Add a `LICENSE` file to specify the terms under which this project may be used and distributed.
