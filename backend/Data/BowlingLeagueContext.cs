using Microsoft.EntityFrameworkCore;

namespace backend.Data;

// ---------------------------------------------------------------------------
// EF Core DbContext for the Bowling League database.
// ---------------------------------------------------------------------------
// This context represents a session with the SQLite database file located in
// the backend/Data folder.
//
// It exposes DbSet<T> properties for the tables we care about:
// - Bowlers
// - Teams
//
// EF Core uses this type to translate LINQ queries in Program.cs into SQL
// that is executed against the BowlingLeague.sqlite database.
public class BowlingLeagueContext : DbContext
{
    public BowlingLeagueContext(DbContextOptions<BowlingLeagueContext> options)
        : base(options)
    {
    }

    // Table sets that map to actual database tables.
    public DbSet<Bowler> Bowlers => Set<Bowler>();
    public DbSet<Team> Teams => Set<Team>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // -------------------------------------------------------------------
        // Map the Bowler entity to the existing "Bowlers" table.
        // -------------------------------------------------------------------
        modelBuilder.Entity<Bowler>(entity =>
        {
            entity.ToTable("Bowlers");

            // Primary key
            entity.HasKey(b => b.BowlerId);

            // Relationship: many bowlers belong to one team (optional).
            entity
                .HasOne(b => b.Team)
                .WithMany(t => t.Bowlers)
                .HasForeignKey(b => b.TeamId);
        });

        // -------------------------------------------------------------------
        // Map the Team entity to the existing "Teams" table.
        // -------------------------------------------------------------------
        modelBuilder.Entity<Team>(entity =>
        {
            entity.ToTable("Teams");

            // Primary key
            entity.HasKey(t => t.TeamId);
        });
    }
}

