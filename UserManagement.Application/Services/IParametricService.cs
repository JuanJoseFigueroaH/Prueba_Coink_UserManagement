using UserManagement.Application.DTOs;

namespace UserManagement.Application.Services;


public interface IParametricService
{
    Task<ApiResponse<IEnumerable<CountryResponse>>> GetCountriesAsync();
    Task<ApiResponse<IEnumerable<StateResponse>>> GetStatesByCountryAsync(int CountryId);
    Task<ApiResponse<IEnumerable<CityResponse>>> GetCitiesByStateAsync(int StateId);
}
