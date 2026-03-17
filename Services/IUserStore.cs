using UserManagementAPI.Contracts;
using UserManagementAPI.Models;

namespace UserManagementAPI.Services;

public interface IUserStore
{
    IReadOnlyCollection<UserRecord> GetAll();
    UserRecord? GetById(int id);
    UserRecord Create(CreateUserRequest request);
    UserRecord? Update(int id, UpdateUserRequest request);
    bool Delete(int id);
    bool EmailExists(string email, int? excludedUserId = null);
}