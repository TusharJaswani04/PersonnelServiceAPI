using System.Collections.Concurrent;
using System.Threading;
using UserManagementAPI.Contracts;
using UserManagementAPI.Models;

namespace UserManagementAPI.Services;

public sealed class InMemoryUserStore : IUserStore
{
    private readonly ConcurrentDictionary<int, UserRecord> _users = new();
    private int _currentId;

    public InMemoryUserStore()
    {
        SeedUsers();
    }

    public IReadOnlyCollection<UserRecord> GetAll()
    {
        return _users.Values
            .OrderBy(user => user.Id)
            .ToArray();
    }

    public UserRecord? GetById(int id)
    {
        return _users.GetValueOrDefault(id);
    }

    public UserRecord Create(CreateUserRequest request)
    {
        var userId = Interlocked.Increment(ref _currentId);
        var now = DateTime.UtcNow;

        var user = new UserRecord(
            userId,
            request.FirstName.Trim(),
            request.LastName.Trim(),
            request.Email.Trim(),
            request.Department.Trim(),
            request.Role.Trim(),
            now,
            now);

        _users[userId] = user;
        return user;
    }

    public UserRecord? Update(int id, UpdateUserRequest request)
    {
        if (!_users.TryGetValue(id, out var existingUser))
        {
            return null;
        }

        var updatedUser = existingUser with
        {
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Email = request.Email.Trim(),
            Department = request.Department.Trim(),
            Role = request.Role.Trim(),
            UpdatedAtUtc = DateTime.UtcNow
        };

        _users[id] = updatedUser;
        return updatedUser;
    }

    public bool Delete(int id)
    {
        return _users.TryRemove(id, out _);
    }

    public bool EmailExists(string email, int? excludedUserId = null)
    {
        var normalizedEmail = email.Trim();
        return _users.Values.Any(user =>
            user.Id != excludedUserId &&
            string.Equals(user.Email, normalizedEmail, StringComparison.OrdinalIgnoreCase));
    }

    private void SeedUsers()
    {
        var seedUsers = new[]
        {
            new CreateUserRequest("Aisha", "Coleman", "aisha.coleman@techhive.local", "HR", "Manager"),
            new CreateUserRequest("Marcus", "Reed", "marcus.reed@techhive.local", "IT", "Administrator"),
            new CreateUserRequest("Nina", "Patel", "nina.patel@techhive.local", "Finance", "Analyst")
        };

        foreach (var seedUser in seedUsers)
        {
            Create(seedUser);
        }
    }
}