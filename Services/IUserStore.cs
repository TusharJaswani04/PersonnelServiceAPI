using PersonnelServiceAPI.Contracts;
using PersonnelServiceAPI.Models;

namespace PersonnelServiceAPI.Services;

public interface IPersonRepository
{
    IReadOnlyCollection<PersonRecord> GetAll();
    PersonRecord? GetById(int id);
    PersonRecord Create(CreatePersonRequest request);
    PersonRecord? Update(int id, UpdatePersonRequest request);
    bool Delete(int id);
    bool EmailExists(string email, int? excludedPersonId = null);
}