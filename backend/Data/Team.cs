namespace backend.Data;

// ---------------------------------------------------------------------------
// EF Core entity representing a row in the "Teams" table.
// ---------------------------------------------------------------------------
public class Team
{
    // Primary key column: TeamID
    public int TeamId { get; set; }

    // Name of the team (e.g., "Marlins", "Sharks").
    public string TeamName { get; set; } = string.Empty;

    // Optional captain reference; not needed for this assignment.
    public int? CaptainId { get; set; }

    // Navigation property for related Bowler rows.
    public ICollection<Bowler> Bowlers { get; set; } = new List<Bowler>();
}

