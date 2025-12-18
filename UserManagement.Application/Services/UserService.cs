using UserManagement.Application.DTOs;
using UserManagement.Domain.Entities;
using UserManagement.Domain.Interfaces;

namespace UserManagement.Application.Services;


public class UserService : IUserService
{
    private readonly IUserRepository _usuarioRepository;

    public UserService(IUserRepository UserRepository)
    {
        _usuarioRepository = UserRepository ?? throw new ArgumentNullException(nameof(UserRepository));
    }

    public async Task<ApiResponse<int>> RegisterUserAsync(RegisterUserRequest request)
    {
        try
        {

            if (request == null)
            {
                return ApiResponse<int>.ErrorResponse("La solicitud no puede ser nula", null, 400);
            }

            var resultado = await _usuarioRepository.RegisterUserAsync(
                request.Name,
                request.Phone,
                request.CountryId,
                request.StateId,
                request.CityId,
                request.Address
            );

            if (resultado.ResultCode == 200)
            {
                return ApiResponse<int>.SuccessResponse(
                    resultado.UserId,
                    resultado.Message,
                    201
                );
            }
            else
            {
                return ApiResponse<int>.ErrorResponse(
                    resultado.Message,
                    new List<string> { resultado.Message },
                    resultado.ResultCode
                );
            }
        }
        catch (Exception ex)
        {
            return ApiResponse<int>.ErrorResponse(
                "Error al registrar el User",
                new List<string> { ex.Message },
                500
            );
        }
    }

    public async Task<ApiResponse<UserResponse>> GetUserByIdAsync(int UserId)
    {
        try
        {
            if (UserId <= 0)
            {
                return ApiResponse<UserResponse>.ErrorResponse(
                    "El ID del User debe ser mayor a cero",
                    null,
                    400
                );
            }

            var User = await _usuarioRepository.GetUserByIdAsync(UserId);

            if (User == null)
            {
                return ApiResponse<UserResponse>.ErrorResponse(
                    "User no encontrado",
                    null,
                    404
                );
            }

            var response = MapearUsuarioAResponse(User);

            return ApiResponse<UserResponse>.SuccessResponse(
                response,
                "User obtenido exitosamente"
            );
        }
        catch (Exception ex)
        {
            return ApiResponse<UserResponse>.ErrorResponse(
                "Error al obtener el User",
                new List<string> { ex.Message },
                500
            );
        }
    }

    public async Task<ApiResponse<IEnumerable<UserResponse>>> GetAllUsersAsync()
    {
        try
        {
            var usuarios = await _usuarioRepository.GetAllUsersAsync();

            var response = usuarios.Select(MapearUsuarioAResponse).ToList();

            return ApiResponse<IEnumerable<UserResponse>>.SuccessResponse(
                response,
                $"Se obtuvieron {response.Count} usuarios"
            );
        }
        catch (Exception ex)
        {
            return ApiResponse<IEnumerable<UserResponse>>.ErrorResponse(
                "Error al obtener los usuarios",
                new List<string> { ex.Message },
                500
            );
        }
    }

    public async Task<ApiResponse<bool>> UpdateUserAsync(int UserId, UpdateUserRequest request)
    {
        try
        {
            if (UserId <= 0)
            {
                return ApiResponse<bool>.ErrorResponse(
                    "El ID del User debe ser mayor a cero",
                    null,
                    400
                );
            }

            if (request == null)
            {
                return ApiResponse<bool>.ErrorResponse(
                    "La solicitud no puede ser nula",
                    null,
                    400
                );
            }

            var resultado = await _usuarioRepository.UpdateUserAsync(
                UserId,
                request.Name,
                request.Phone,
                request.CountryId,
                request.StateId,
                request.CityId,
                request.Address
            );

            if (resultado.ResultCode == 200)
            {
                return ApiResponse<bool>.SuccessResponse(
                    true,
                    resultado.Message
                );
            }
            else
            {
                return ApiResponse<bool>.ErrorResponse(
                    resultado.Message,
                    new List<string> { resultado.Message },
                    resultado.ResultCode
                );
            }
        }
        catch (Exception ex)
        {
            return ApiResponse<bool>.ErrorResponse(
                "Error al actualizar el User",
                new List<string> { ex.Message },
                500
            );
        }
    }

    public async Task<ApiResponse<bool>> DeleteUserAsync(int UserId)
    {
        try
        {
            if (UserId <= 0)
            {
                return ApiResponse<bool>.ErrorResponse(
                    "El ID del User debe ser mayor a cero",
                    null,
                    400
                );
            }

            var resultado = await _usuarioRepository.DeleteUserAsync(UserId);

            if (resultado.ResultCode == 200)
            {
                return ApiResponse<bool>.SuccessResponse(
                    true,
                    resultado.Message
                );
            }
            else
            {
                return ApiResponse<bool>.ErrorResponse(
                    resultado.Message,
                    new List<string> { resultado.Message },
                    resultado.ResultCode
                );
            }
        }
        catch (Exception ex)
        {
            return ApiResponse<bool>.ErrorResponse(
                "Error al eliminar el User",
                new List<string> { ex.Message },
                500
            );
        }
    }

    private UserResponse MapearUsuarioAResponse(User User)
    {
        return new UserResponse
        {
            UserId = User.UserId,
            Name = User.Name,
            Phone = User.Phone,
            CountryId = User.CountryId,
            CountryName = User.CountryName,
            StateId = User.StateId,
            StateName = User.StateName,
            CityId = User.CityId,
            CityName = User.CityName,
            Address = User.Address,
            Active = User.Active,
            CreatedAt = User.CreatedAt,
            UpdatedAt = User.UpdatedAt
        };
    }
}
