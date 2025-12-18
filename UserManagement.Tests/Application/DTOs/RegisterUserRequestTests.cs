using FluentAssertions;
using UserManagement.Application.DTOs;
using Xunit;

namespace UserManagement.Tests.Application.DTOs;

public class RegisterUserRequestTests
{
    [Fact]
    public void RegisterUserRequest_ShouldCreateInstance_WithValidData()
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

        request.Should().NotBeNull();
        request.Name.Should().Be("Juan Pérez");
        request.Phone.Should().Be("3001234567");
        request.CountryId.Should().Be(1);
        request.StateId.Should().Be(1);
        request.CityId.Should().Be(1);
        request.Address.Should().Be("Calle 123 #45-67");
    }

    [Theory]
    [InlineData("", "3001234567", 1, 1, 1, "Calle 123")]
    [InlineData("Juan", "", 1, 1, 1, "Calle 123")]
    [InlineData("Juan", "3001234567", 0, 1, 1, "Calle 123")]
    [InlineData("Juan", "3001234567", 1, 0, 1, "Calle 123")]
    [InlineData("Juan", "3001234567", 1, 1, 0, "Calle 123")]
    [InlineData("Juan", "3001234567", 1, 1, 1, "")]
    public void RegisterUserRequest_ShouldAcceptInvalidData_ForValidation(
        string name, string phone, int countryId, int stateId, int cityId, string address)
    {
        var request = new RegisterUserRequest
        {
            Name = name,
            Phone = phone,
            CountryId = countryId,
            StateId = stateId,
            CityId = cityId,
            Address = address
        };

        request.Should().NotBeNull();
    }
}
