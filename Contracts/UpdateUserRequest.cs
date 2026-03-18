namespace PersonnelServiceAPI.Contracts;

public sealed record UpdatePersonRequest(
    string FirstName,
    string LastName,
    string Email,
    string Department,
    string Role);