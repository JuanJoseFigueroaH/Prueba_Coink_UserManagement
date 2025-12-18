using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.DTOs;
using UserManagement.Application.Services;

namespace UserManagement.API.Controllers;


[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ParametricasController : ControllerBase
{
    private readonly IParametricService _parametricasService;
    private readonly ILogger<ParametricasController> _logger;

    public ParametricasController(IParametricService ParametricService, ILogger<ParametricasController> logger)
    {
        _parametricasService = ParametricService ?? throw new ArgumentNullException(nameof(ParametricService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }


    [HttpGet("paises")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<CountryResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<CountryResponse>>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ObtenerPaises()
    {
        _logger.LogInformation("Obteniendo lista de países");

        var resultado = await _parametricasService.GetCountriesAsync();

        if (resultado.Success)
        {
            return Ok(resultado);
        }

        _logger.LogError("Error al obtener países: {Message}", resultado.Message);
        return StatusCode(resultado.StatusCode, resultado);
    }


    [HttpGet("paises/{CountryId}/departamentos")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<StateResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<StateResponse>>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<StateResponse>>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ObtenerDepartamentosPorPais(int CountryId)
    {
        _logger.LogInformation("Obteniendo departamentos del país con ID: {CountryId}", CountryId);

        var resultado = await _parametricasService.GetStatesByCountryAsync(CountryId);

        if (resultado.Success)
        {
            return Ok(resultado);
        }

        _logger.LogWarning("Error al obtener departamentos del país {CountryId}: {Message}", CountryId, resultado.Message);
        return StatusCode(resultado.StatusCode, resultado);
    }


    [HttpGet("departamentos/{StateId}/municipios")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<CityResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<CityResponse>>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<CityResponse>>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ObtenerMunicipiosPorDepartamento(int StateId)
    {
        _logger.LogInformation("Obteniendo municipios del State con ID: {StateId}", StateId);

        var resultado = await _parametricasService.GetCitiesByStateAsync(StateId);

        if (resultado.Success)
        {
            return Ok(resultado);
        }

        _logger.LogWarning("Error al obtener municipios del State {StateId}: {Message}", StateId, resultado.Message);
        return StatusCode(resultado.StatusCode, resultado);
    }
}
