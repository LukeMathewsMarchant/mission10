namespace backend.Data;

// ---------------------------------------------------------------------------
// EF Core entity representing a row in the "Bowlers" table.
// ---------------------------------------------------------------------------
// The property names and types are chosen to closely match the existing
// BowlingLeague.sqlite schema.
public class Bowler
{
    // Primary key column: BowlerID
    public int BowlerId { get; set; }

    // Name components
    public string BowlerLastName { get; set; } = string.Empty;
    public string BowlerFirstName { get; set; } = string.Empty;
    public string? BowlerMiddleInit { get; set; }

    // Address information
    public string BowlerAddress { get; set; } = string.Empty;
    public string BowlerCity { get; set; } = string.Empty;
    public string BowlerState { get; set; } = string.Empty;
    public string BowlerZip { get; set; } = string.Empty;

    // Contact info
    public string BowlerPhoneNumber { get; set; } = string.Empty;

    // Foreign key linking to the Teams table.
    public int? TeamId { get; set; }

    // Navigation property. EF Core will populate this when we use Include(b => b.Team).
    public Team? Team { get; set; }
}

