using UserManagement.Application.DTOs;
using UserManagement.Domain.Entities;
using UserManagement.Domain.Interfaces;

namespace UserManagement.Application.Services;


public class ParametricService : IParametricService
{
    private readonly IParametricRepository _parametricasRepository;

    public ParametricService(IParametricRepository ParametricRepository)
    {
        _parametricasRepository = ParametricRepository ?? throw new ArgumentNullException(nameof(ParametricRepository));
    }

    public async Task<ApiResponse<IEnumerable<CountryResponse>>> GetCountriesAsync()
    {
        try
        {
            var paises = await _parametricasRepository.GetCountriesAsync();

            var response = paises.Select(p => new CountryResponse
            {
                CountryId = p.CountryId,
                CountryName = p.CountryName,
                IsoCode = p.IsoCode
            }).ToList();

            return ApiResponse<IEnumerable<CountryResponse>>.SuccessResponse(
                response,
                $"Se obtuvieron {response.Count} países"
            );
        }
        catch (Exception ex)
        {
            return ApiResponse<IEnumerable<CountryResponse>>.ErrorResponse(
                "Error al obtener los países",
                new List<string> { ex.Message },
                500
            );
        }
    }

    public async Task<ApiResponse<IEnumerable<StateResponse>>> GetStatesByCountryAsync(int CountryId)
    {
        try
        {
            if (CountryId <= 0)
            {
                return ApiResponse<IEnumerable<StateResponse>>.ErrorResponse(
                    "El ID del país debe ser mayor a cero",
                    null,
                    400
                );
            }

            var departamentos = await _parametricasRepository.GetStatesByCountryAsync(CountryId);

            var response = departamentos.Select(d => new StateResponse
            {
                StateId = d.StateId,
                StateName = d.StateName,
                StateCode = d.StateCode
            }).ToList();

            return ApiResponse<IEnumerable<StateResponse>>.SuccessResponse(
                response,
                $"Se obtuvieron {response.Count} departamentos"
            );
        }
        catch (Exception ex)
        {
            return ApiResponse<IEnumerable<StateResponse>>.ErrorResponse(
                "Error al obtener los departamentos",
                new List<string> { ex.Message },
                500
            );
        }
    }

    public async Task<ApiResponse<IEnumerable<CityResponse>>> GetCitiesByStateAsync(int StateId)
    {
        try
        {
            if (StateId <= 0)
            {
                return ApiResponse<IEnumerable<CityResponse>>.ErrorResponse(
                    "El ID del State debe ser mayor a cero",
                    null,
                    400
                );
            }

            var municipios = await _parametricasRepository.GetCitiesByStateAsync(StateId);

            var response = municipios.Select(m => new CityResponse
            {
                CityId = m.CityId,
                CityName = m.CityName,
                CityCode = m.CityCode
            }).ToList();

            return ApiResponse<IEnumerable<CityResponse>>.SuccessResponse(
                response,
                $"Se obtuvieron {response.Count} municipios"
            );
        }
        catch (Exception ex)
        {
            return ApiResponse<IEnumerable<CityResponse>>.ErrorResponse(
                "Error al obtener los municipios",
                new List<string> { ex.Message },
                500
            );
        }
    }
}
