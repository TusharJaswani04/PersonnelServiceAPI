using System.Net.Mail;
using PersonnelServiceAPI.Contracts;

namespace PersonnelServiceAPI.Validation;

public static class PersonRequestValidator
{
    public static Dictionary<string, string[]> Validate(CreatePersonRequest request)
    {
        return ValidateFields(
            request.FirstName,
            request.LastName,
            request.Email,
            request.Department,
            request.Role);
    }

    public static Dictionary<string, string[]> Validate(UpdatePersonRequest request)
    {
        return ValidateFields(
            request.FirstName,
            request.LastName,
            request.Email,
            request.Department,
            request.Role);
    }

    private static Dictionary<string, string[]> ValidateFields(
        string firstName,
        string lastName,
        string email,
        string department,
        string role)
    {
        var errors = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);

        AddIfInvalid(errors, "firstName", firstName, 2, 50);
        AddIfInvalid(errors, "lastName", lastName, 2, 50);
        AddIfInvalid(errors, "department", department, 2, 100);
        AddIfInvalid(errors, "role", role, 2, 100);

        if (string.IsNullOrWhiteSpace(email))
        {
            errors["email"] = ["Email is required."];
            return errors;
        }

        if (!MailAddress.TryCreate(email.Trim(), out _))
        {
            errors["email"] = ["Email must be a valid email address."];
        }

        return errors;
    }

    private static void AddIfInvalid(
        IDictionary<string, string[]> errors,
        string fieldName,
        string value,
        int minLength,
        int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            errors[fieldName] = [$"{fieldName} is required."];
            return;
        }

        var trimmedValue = value.Trim();
        if (trimmedValue.Length < minLength || trimmedValue.Length > maxLength)
        {
            errors[fieldName] = [$"{fieldName} must be between {minLength} and {maxLength} characters."];
        }
    }
}