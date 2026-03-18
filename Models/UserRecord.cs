namespace PersonnelServiceAPI.Models;

public sealed record PersonRecord(
    int Id,
    string FirstName,
    string LastName,
    string Email,
    string Department,
    string Role,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);