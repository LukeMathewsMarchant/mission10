using backend.Data;
using Microsoft.EntityFrameworkCore;

// ---------------------------------------------------------------------------
// Application bootstrap
// ---------------------------------------------------------------------------
// This is the main entry point for the ASP.NET Core backend that will serve
// data to our React frontend.
//
// In this file we:
// - Register Entity Framework Core and configure it to use the SQLite database
//   file in the "Data" folder.
// - Expose a minimal API endpoint that returns bowler information for
//   the React app to display.

var builder = WebApplication.CreateSlimBuilder(args);

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// ---------------------------------------------------------------------------
// Configure Entity Framework Core + SQLite.
// ---------------------------------------------------------------------------
// The SQLite database file "BowlingLeague.sqlite" should be placed in the
// backend/Data folder of this project (NOT in a Models folder), for example:
//   /Users/.../mission10/backend/backend/Data/BowlingLeague.sqlite
//
// The content root at runtime is this project folder:
//   /Users/.../mission10/backend/backend
// Using a relative connection string ("Data/BowlingLeague.sqlite") keeps the
// database path simple and works on any machine.
builder.Services.AddDbContext<BowlingLeagueContext>(options =>
    options.UseSqlite("Data Source=Data/BowlingLeague.sqlite")
);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// app.UseHttpsRedirection(); // Optional for local development.

// ---------------------------------------------------------------------------
// Minimal API endpoint to return bowler data to the React frontend.
// ---------------------------------------------------------------------------
// Route: GET /api/bowlers
//
// Behavior:
// - Uses EF Core (BowlingLeagueContext) to query the SQLite database.
// - Joins bowlers with their teams.
// - Filters to ONLY the "Marlins" and "Sharks" teams (per rubric).
// - Projects the results into BowlerDto objects that match what the React app
//   expects (first/middle/last name, team name, address, city, state, zip,
//   phone number).
app.MapGet("/api/bowlers", async (BowlingLeagueContext db) =>
{
    // Build the EF Core query.
    // Include the Team navigation property so we can access TeamName.
    var query =
        db.Bowlers
            .Include(b => b.Team)
            .Where(b =>
                b.Team != null &&
                (b.Team.TeamName == "Marlins" || b.Team.TeamName == "Sharks")
            )
            .OrderBy(b => b.BowlerLastName)
            .ThenBy(b => b.BowlerFirstName)
            .Select(b => new BowlerDto(
                FirstName: b.BowlerFirstName,
                MiddleInitial: b.BowlerMiddleInit,
                LastName: b.BowlerLastName,
                TeamName: b.Team!.TeamName,
                Address: b.BowlerAddress,
                City: b.BowlerCity,
                State: b.BowlerState,
                Zip: b.BowlerZip,
                PhoneNumber: b.BowlerPhoneNumber
            ));

    // Execute the query asynchronously and materialize the results into a list.
    var results = await query.ToListAsync();

    // ASP.NET Core will automatically serialize this list of DTOs to JSON.
    return Results.Ok(results);
})
.WithName("GetBowlers")
.WithOpenApi();

app.Run();