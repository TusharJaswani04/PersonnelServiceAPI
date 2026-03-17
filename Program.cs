using UserManagementAPI.Contracts;
using UserManagementAPI.Middleware;
using UserManagementAPI.Options;
using UserManagementAPI.Services;
using UserManagementAPI.Validation;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.Configure<ApiAuthenticationOptions>(
    builder.Configuration.GetSection(ApiAuthenticationOptions.SectionName));
builder.Services.AddSingleton<IUserStore, InMemoryUserStore>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseWhen(
    context => context.Request.Path.StartsWithSegments("/api"),
    branch =>
    {
        branch.UseMiddleware<ApiAuthenticationMiddleware>();
        branch.UseMiddleware<RequestResponseLoggingMiddleware>();
    });

app.MapGet("/", () => Results.Ok(new
{
    name = "User Management API",
    version = "1.0.0",
    documentation = "/openapi/v1.json",
    health = "/health"
}));

app.MapGet("/health", () => Results.Ok(new { status = "Healthy" }));

var usersGroup = app.MapGroup("/api/users");

usersGroup.MapGet("/", (IUserStore userStore) => Results.Ok(userStore.GetAll()));

usersGroup.MapGet("/{id:int}", (int id, IUserStore userStore) =>
{
    var user = userStore.GetById(id);
    return user is null
        ? Results.NotFound(new ApiErrorResponse("User not found.", new Dictionary<string, string[]>
        {
            ["id"] = ["No user exists for the supplied id."]
        }))
        : Results.Ok(user);
});

usersGroup.MapPost("/", (CreateUserRequest request, IUserStore userStore) =>
{
    var errors = UserRequestValidator.Validate(request);

    if (userStore.EmailExists(request.Email))
    {
        errors["email"] = ["A user with this email address already exists."];
    }

    if (errors.Count > 0)
    {
        return Results.ValidationProblem(errors);
    }

    var createdUser = userStore.Create(request);
    return Results.Created($"/api/users/{createdUser.Id}", createdUser);
});

usersGroup.MapPut("/{id:int}", (int id, UpdateUserRequest request, IUserStore userStore) =>
{
    var errors = UserRequestValidator.Validate(request);

    if (userStore.EmailExists(request.Email, id))
    {
        errors["email"] = ["A user with this email address already exists."];
    }

    if (errors.Count > 0)
    {
        return Results.ValidationProblem(errors);
    }

    var updatedUser = userStore.Update(id, request);
    return updatedUser is null
        ? Results.NotFound(new ApiErrorResponse("User not found.", new Dictionary<string, string[]>
        {
            ["id"] = ["No user exists for the supplied id."]
        }))
        : Results.Ok(updatedUser);
});

usersGroup.MapDelete("/{id:int}", (int id, IUserStore userStore) =>
    userStore.Delete(id)
        ? Results.NoContent()
        : Results.NotFound(new ApiErrorResponse("User not found.", new Dictionary<string, string[]>
        {
            ["id"] = ["No user exists for the supplied id."]
        })));

app.Run();
