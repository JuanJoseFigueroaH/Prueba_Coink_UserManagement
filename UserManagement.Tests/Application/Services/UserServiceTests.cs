using FluentAssertions;
using Moq;
using UserManagement.Application.DTOs;
using UserManagement.Application.Services;
using UserManagement.Domain.Entities;
using UserManagement.Domain.Interfaces;
using Xunit;

namespace UserManagement.Tests.Application.Services;

public class UserServiceTests
{
    private readonly Mock<IUserRepository> _mockUserRepository;
    private readonly UserService _userService;

    public UserServiceTests()
    {
        _mockUserRepository = new Mock<IUserRepository>();
        _userService = new UserService(_mockUserRepository.Object);
    }

    [Fact]
    public async Task RegisterUserAsync_ShouldReturnSuccess_WhenDataIsValid()
    {
        var request = new RegisterUserRequest
        {
            Name = "Juan Pérez",
            Phone = "3001234567",
            CountryId = 1,
            StateId = 1,
            CityId = 1,
            Address = "Calle 123 #45-67"
        };

        _mockUserRepository
            .Setup(x => x.RegisterUserAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<int>(),
                It.IsAny<int>(),
                It.IsAny<int>(),
                It.IsAny<string>()))
            .ReturnsAsync((1, "Usuario registrado exitosamente", 200));

        var result = await _userService.RegisterUserAsync(request);

        result.Should().NotBeNull();
        result.Success.Should().BeTrue();
        result.StatusCode.Should().Be(201);
        result.Data.Should().Be(1);
        _mockUserRepository.Verify(x => x.RegisterUserAsync(
            request.Name,
            request.Phone,
            request.CountryId,
            request.StateId,
            request.CityId,
            request.Address), Times.Once);
    }

    [Fact]
    public async Task RegisterUserAsync_ShouldReturnError_WhenNameIsEmpty()
    {
        var request = new RegisterUserRequest
        {
            Name = "",
            Phone = "3001234567",
            CountryId = 1,
            StateId = 1,
            CityId = 1,
            Address = "Calle 123"
        };

        _mockUserRepository
            .Setup(x => x.RegisterUserAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<int>(),
                It.IsAny<int>(),
                It.IsAny<int>(),
                It.IsAny<string>()))
            .ReturnsAsync((0, "El nombre es obligatorio", 400));

        var result = await _userService.RegisterUserAsync(request);

        result.Should().NotBeNull();
        result.Success.Should().BeFalse();
        result.StatusCode.Should().Be(400);
    }

    [Fact]
    public async Task GetUserByIdAsync_ShouldReturnUser_WhenUserExists()
    {
        var expectedUser = new User
        {
            UserId = 1,
            Name = "Juan Pérez",
            Phone = "3001234567",
            CountryId = 1,
            CountryName = "Colombia",
            StateId = 1,
            StateName = "Antioquia",
            CityId = 1,
            CityName = "Medellín",
            Address = "Calle 123",
            Active = true
        };

        _mockUserRepository
            .Setup(x => x.GetUserByIdAsync(1))
            .ReturnsAsync(expectedUser);

        var result = await _userService.GetUserByIdAsync(1);

        result.Should().NotBeNull();
        result.Success.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.UserId.Should().Be(1);
        result.Data.Name.Should().Be("Juan Pérez");
    }

    [Fact]
    public async Task GetUserByIdAsync_ShouldReturnNotFound_WhenUserDoesNotExist()
    {
        _mockUserRepository
            .Setup(x => x.GetUserByIdAsync(999))
            .ReturnsAsync((User?)null);

        var result = await _userService.GetUserByIdAsync(999);

        result.Should().NotBeNull();
        result.Success.Should().BeFalse();
        result.StatusCode.Should().Be(404);
        result.Data.Should().BeNull();
    }

    [Fact]
    public async Task GetAllUsersAsync_ShouldReturnListOfUsers()
    {
        var expectedUsers = new List<User>
        {
            new User { UserId = 1, Name = "Juan Pérez", Phone = "3001234567" },
            new User { UserId = 2, Name = "María García", Phone = "3007654321" }
        };

        _mockUserRepository
            .Setup(x => x.GetAllUsersAsync())
            .ReturnsAsync(expectedUsers);

        var result = await _userService.GetAllUsersAsync();

        result.Should().NotBeNull();
        result.Success.Should().BeTrue();
        result.Data.Should().HaveCount(2);
        result.Data.First().Name.Should().Be("Juan Pérez");
    }

    [Fact]
    public async Task UpdateUserAsync_ShouldReturnSuccess_WhenDataIsValid()
    {
        var request = new UpdateUserRequest
        {
            Name = "Juan Pérez Actualizado",
            Phone = "3009876543",
            CountryId = 1,
            StateId = 1,
            CityId = 1,
            Address = "Nueva Calle 456"
        };

        _mockUserRepository
            .Setup(x => x.UpdateUserAsync(
                It.IsAny<int>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<int>(),
                It.IsAny<int>(),
                It.IsAny<int>(),
                It.IsAny<string>()))
            .ReturnsAsync(("Usuario actualizado exitosamente", 200));

        var result = await _userService.UpdateUserAsync(1, request);

        result.Should().NotBeNull();
        result.Success.Should().BeTrue();
        result.StatusCode.Should().Be(200);
    }

    [Fact]
    public async Task DeleteUserAsync_ShouldReturnSuccess_WhenUserExists()
    {
        _mockUserRepository
            .Setup(x => x.DeleteUserAsync(1))
            .ReturnsAsync(("Usuario eliminado exitosamente", 200));

        var result = await _userService.DeleteUserAsync(1);

        result.Should().NotBeNull();
        result.Success.Should().BeTrue();
        result.StatusCode.Should().Be(200);
    }

    [Fact]
    public async Task DeleteUserAsync_ShouldReturnNotFound_WhenUserDoesNotExist()
    {
        _mockUserRepository
            .Setup(x => x.DeleteUserAsync(999))
            .ReturnsAsync(("El usuario no existe", 404));

        var result = await _userService.DeleteUserAsync(999);

        result.Should().NotBeNull();
        result.Success.Should().BeFalse();
        result.StatusCode.Should().Be(404);
    }
}
