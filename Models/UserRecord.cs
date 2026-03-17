namespace UserManagementAPI.Models;

public sealed record UserRecord(
    int Id,
    string FirstName,
    string LastName,
    string Email,
    string Department,
    string Role,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);