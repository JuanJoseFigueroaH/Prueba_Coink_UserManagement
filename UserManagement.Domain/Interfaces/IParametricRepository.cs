using UserManagement.Domain.Entities;

namespace UserManagement.Domain.Interfaces;

public interface IParametricRepository
{
    Task<IEnumerable<Country>> GetCountriesAsync();

    Task<IEnumerable<State>> GetStatesByCountryAsync(int countryId);

    Task<IEnumerable<City>> GetCitiesByStateAsync(int stateId);
}
