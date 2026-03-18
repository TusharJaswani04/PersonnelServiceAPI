namespace PersonnelServiceAPI.Contracts;

public sealed record ApiErrorResponse(string Error, Dictionary<string, string[]>? Details = null);