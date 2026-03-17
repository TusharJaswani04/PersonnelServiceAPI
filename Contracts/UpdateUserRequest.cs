namespace UserManagementAPI.Contracts;

public sealed record UpdateUserRequest(
    string FirstName,
    string LastName,
    string Email,
    string Department,
    string Role);