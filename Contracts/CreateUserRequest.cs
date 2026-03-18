namespace PersonnelServiceAPI.Contracts;

public sealed record CreatePersonRequest(
    string FirstName,
    string LastName,
    string Email,
    string Department,
    string Role);