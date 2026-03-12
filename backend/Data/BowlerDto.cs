namespace backend.Data;

// ---------------------------------------------------------------------------
// Data Transfer Object (DTO) used by the API endpoint in Program.cs
// to send bowler information to the React frontend.
// ---------------------------------------------------------------------------
// This keeps the API contract simple and focused on the fields required
// by the assignment, rather than exposing the entire EF Core entity.
public record BowlerDto(
    string FirstName,
    string? MiddleInitial,
    string LastName,
    string TeamName,
    string Address,
    string City,
    string State,
    string Zip,
    string PhoneNumber
);

