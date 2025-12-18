using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.DTOs;
using UserManagement.Application.Services;

namespace UserManagement.API.Controllers;


[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class UsuariosController : ControllerBase
{
    private readonly IUserService _usuarioService;
    private readonly ILogger<UsuariosController> _logger;

    public UsuariosController(IUserService UserService, ILogger<UsuariosController> logger)
    {
        _usuarioService = UserService ?? throw new ArgumentNullException(nameof(UserService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }


    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RegistrarUsuario([FromBody] RegisterUserRequest request)
    {
        _logger.LogInformation("Iniciando registro de User: {Name}", request.Name);

        if (!ModelState.IsValid)
        {
            var errores = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();

            return BadRequest(ApiResponse<int>.ErrorResponse(
                "Errores de validación",
                errores,
                400
            ));
        }

        var resultado = await _usuarioService.RegisterUserAsync(request);

        if (resultado.Success)
        {
            _logger.LogInformation("User registrado exitosamente con ID: {UserId}", resultado.Data);
            return CreatedAtAction(
                nameof(ObtenerUsuarioPorId),
                new { id = resultado.Data },
                resultado
            );
        }

        _logger.LogWarning("Error al registrar User: {Message}", resultado.Message);
        return StatusCode(resultado.StatusCode, resultado);
    }


    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponse<UserResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<UserResponse>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<UserResponse>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ObtenerUsuarioPorId(int id)
    {
        _logger.LogInformation("Obteniendo User con ID: {UserId}", id);

        var resultado = await _usuarioService.GetUserByIdAsync(id);

        if (resultado.Success)
        {
            return Ok(resultado);
        }

        _logger.LogWarning("User con ID {UserId} no encontrado", id);
        return StatusCode(resultado.StatusCode, resultado);
    }


    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<UserResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<UserResponse>>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ObtenerTodosUsuarios()
    {
        _logger.LogInformation("Obteniendo todos los usuarios");

        var resultado = await _usuarioService.GetAllUsersAsync();

        if (resultado.Success)
        {
            return Ok(resultado);
        }

        _logger.LogError("Error al obtener usuarios: {Message}", resultado.Message);
        return StatusCode(resultado.StatusCode, resultado);
    }


    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ActualizarUsuario(int id, [FromBody] UpdateUserRequest request)
    {
        _logger.LogInformation("Actualizando User con ID: {UserId}", id);

        if (!ModelState.IsValid)
        {
            var errores = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();

            return BadRequest(ApiResponse<bool>.ErrorResponse(
                "Errores de validación",
                errores,
                400
            ));
        }

        var resultado = await _usuarioService.UpdateUserAsync(id, request);

        if (resultado.Success)
        {
            _logger.LogInformation("User con ID {UserId} actualizado exitosamente", id);
            return Ok(resultado);
        }

        _logger.LogWarning("Error al actualizar User con ID {UserId}: {Message}", id, resultado.Message);
        return StatusCode(resultado.StatusCode, resultado);
    }


    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> EliminarUsuario(int id)
    {
        _logger.LogInformation("Eliminando User con ID: {UserId}", id);

        var resultado = await _usuarioService.DeleteUserAsync(id);

        if (resultado.Success)
        {
            _logger.LogInformation("User con ID {UserId} eliminado exitosamente", id);
            return Ok(resultado);
        }

        _logger.LogWarning("Error al eliminar User con ID {UserId}: {Message}", id, resultado.Message);
        return StatusCode(resultado.StatusCode, resultado);
    }
}
