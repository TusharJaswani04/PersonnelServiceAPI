using System.Collections.Concurrent;
using System.Threading;
using PersonnelServiceAPI.Contracts;
using PersonnelServiceAPI.Models;

namespace PersonnelServiceAPI.Services;

public sealed class InMemoryPersonRepository : IPersonRepository
{
    private readonly ConcurrentDictionary<int, PersonRecord> _persons = new();
    private int _currentId;

    public InMemoryPersonRepository()
    {
        SeedPersons();
    }

    public IReadOnlyCollection<PersonRecord> GetAll()
    {
        return _persons.Values
            .OrderBy(person => person.Id)
            .ToArray();
    }

    public PersonRecord? GetById(int id)
    {
        return _persons.GetValueOrDefault(id);
    }

    public PersonRecord Create(CreatePersonRequest request)
    {
        var personId = Interlocked.Increment(ref _currentId);
        var now = DateTime.UtcNow;

        var person = new PersonRecord(
            personId,
            request.FirstName.Trim(),
            request.LastName.Trim(),
            request.Email.Trim(),
            request.Department.Trim(),
            request.Role.Trim(),
            now,
            now);

        _persons[personId] = person;
        return person;
    }

    public PersonRecord? Update(int id, UpdatePersonRequest request)
    {
        if (!_persons.TryGetValue(id, out var existingPerson))
        {
            return null;
        }

        var updatedPerson = existingPerson with
        {
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Email = request.Email.Trim(),
            Department = request.Department.Trim(),
            Role = request.Role.Trim(),
            UpdatedAtUtc = DateTime.UtcNow
        };

        _persons[id] = updatedPerson;
        return updatedPerson;
    }

    public bool Delete(int id)
    {
        return _persons.TryRemove(id, out _);
    }

    public bool EmailExists(string email, int? excludedPersonId = null)
    {
        var normalizedEmail = email.Trim();
        return _persons.Values.Any(person =>
            person.Id != excludedPersonId &&
            string.Equals(person.Email, normalizedEmail, StringComparison.OrdinalIgnoreCase));
    }

    private void SeedPersons()
    {
        var seedPersons = new[]
        {
            new CreatePersonRequest("Aisha", "Coleman", "aisha.coleman@techhive.local", "HR", "Manager"),
            new CreatePersonRequest("Marcus", "Reed", "marcus.reed@techhive.local", "IT", "Administrator"),
            new CreatePersonRequest("Nina", "Patel", "nina.patel@techhive.local", "Finance", "Analyst")
        };

        foreach (var seedPerson in seedPersons)
        {
            Create(seedPerson);
        }
    }
}