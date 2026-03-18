namespace PersonnelServiceAPI.Options;

public sealed class ApiAuthenticationOptions
{
    public const string SectionName = "ApiAuthentication";

    public string BearerToken { get; init; } = string.Empty;
}