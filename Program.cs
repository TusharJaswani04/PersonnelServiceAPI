using PersonnelServiceAPI.Contracts;
using PersonnelServiceAPI.Middleware;
using PersonnelServiceAPI.Options;
using PersonnelServiceAPI.Services;
using PersonnelServiceAPI.Validation;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.Configure<ApiAuthenticationOptions>(
    builder.Configuration.GetSection(ApiAuthenticationOptions.SectionName));
builder.Services.AddSingleton<IPersonRepository, InMemoryPersonRepository>();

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
    name = "Personnel Service API",
    version = "1.0.0",
    documentation = "/openapi/v1.json",
    health = "/health"
}));

app.MapGet("/health", () => Results.Ok(new { status = "Healthy" }));

var personsGroup = app.MapGroup("/api/persons");

personsGroup.MapGet("/", (IPersonRepository personRepository) => Results.Ok(personRepository.GetAll()));

personsGroup.MapGet("/{id:int}", (int id, IPersonRepository personRepository) =>
{
    var person = personRepository.GetById(id);
    return person is null
        ? Results.NotFound(new ApiErrorResponse("Person not found.", new Dictionary<string, string[]>
        {
            ["id"] = ["No person exists for the supplied id."]
        }))
        : Results.Ok(person);
});

personsGroup.MapPost("/", (CreatePersonRequest request, IPersonRepository personRepository) =>
{
    var errors = PersonRequestValidator.Validate(request);

    if (personRepository.EmailExists(request.Email))
    {
        errors["email"] = ["A person with this email address already exists."];
    }

    if (errors.Count > 0)
    {
        return Results.ValidationProblem(errors);
    }

    var createdPerson = personRepository.Create(request);
    return Results.Created($"/api/persons/{createdPerson.Id}", createdPerson);
});

personsGroup.MapPut("/{id:int}", (int id, UpdatePersonRequest request, IPersonRepository personRepository) =>
{
    var errors = PersonRequestValidator.Validate(request);

    if (personRepository.EmailExists(request.Email, id))
    {
        errors["email"] = ["A person with this email address already exists."];
    }

    if (errors.Count > 0)
    {
        return Results.ValidationProblem(errors);
    }

    var updatedPerson = personRepository.Update(id, request);
    return updatedPerson is null
        ? Results.NotFound(new ApiErrorResponse("Person not found.", new Dictionary<string, string[]>
        {
            ["id"] = ["No person exists for the supplied id."]
        }))
        : Results.Ok(updatedPerson);
});

personsGroup.MapDelete("/{id:int}", (int id, IPersonRepository personRepository) =>
    personRepository.Delete(id)
        ? Results.NoContent()
        : Results.NotFound(new ApiErrorResponse("Person not found.", new Dictionary<string, string[]>
        {
            ["id"] = ["No person exists for the supplied id."]
        })));

app.Run();
