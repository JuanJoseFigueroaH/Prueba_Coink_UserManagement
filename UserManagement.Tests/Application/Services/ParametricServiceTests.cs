using FluentAssertions;
using Moq;
using UserManagement.Application.Services;
using UserManagement.Domain.Entities;
using UserManagement.Domain.Interfaces;
using Xunit;

namespace UserManagement.Tests.Application.Services;

public class ParametricServiceTests
{
    private readonly Mock<IParametricRepository> _mockParametricRepository;
    private readonly ParametricService _parametricService;

    public ParametricServiceTests()
    {
        _mockParametricRepository = new Mock<IParametricRepository>();
        _parametricService = new ParametricService(_mockParametricRepository.Object);
    }

    [Fact]
    public async Task GetCountriesAsync_ShouldReturnListOfCountries()
    {
        var expectedCountries = new List<Country>
        {
            new Country { CountryId = 1, CountryName = "Colombia", IsoCode = "COL" },
            new Country { CountryId = 2, CountryName = "México", IsoCode = "MEX" }
        };

        _mockParametricRepository
            .Setup(x => x.GetCountriesAsync())
            .ReturnsAsync(expectedCountries);

        var result = await _parametricService.GetCountriesAsync();

        result.Should().NotBeNull();
        result.Success.Should().BeTrue();
        result.Data.Should().HaveCount(2);
        result.Data.First().CountryName.Should().Be("Colombia");
        _mockParametricRepository.Verify(x => x.GetCountriesAsync(), Times.Once);
    }

    [Fact]
    public async Task GetCountriesAsync_ShouldReturnEmptyList_WhenNoCountriesExist()
    {
        _mockParametricRepository
            .Setup(x => x.GetCountriesAsync())
            .ReturnsAsync(new List<Country>());

        var result = await _parametricService.GetCountriesAsync();

        result.Should().NotBeNull();
        result.Success.Should().BeTrue();
        result.Data.Should().BeEmpty();
    }

    [Fact]
    public async Task GetStatesByCountryAsync_ShouldReturnListOfStates()
    {
        var expectedStates = new List<State>
        {
            new State { StateId = 1, StateName = "Antioquia", StateCode = "ANT" },
            new State { StateId = 2, StateName = "Cundinamarca", StateCode = "CUN" }
        };

        _mockParametricRepository
            .Setup(x => x.GetStatesByCountryAsync(1))
            .ReturnsAsync(expectedStates);

        var result = await _parametricService.GetStatesByCountryAsync(1);

        result.Should().NotBeNull();
        result.Success.Should().BeTrue();
        result.Data.Should().HaveCount(2);
        result.Data.First().StateName.Should().Be("Antioquia");
    }

    [Fact]
    public async Task GetCitiesByStateAsync_ShouldReturnListOfCities()
    {
        var expectedCities = new List<City>
        {
            new City { CityId = 1, CityName = "Medellín", CityCode = "MED" },
            new City { CityId = 2, CityName = "Envigado", CityCode = "ENV" }
        };

        _mockParametricRepository
            .Setup(x => x.GetCitiesByStateAsync(1))
            .ReturnsAsync(expectedCities);

        var result = await _parametricService.GetCitiesByStateAsync(1);

        result.Should().NotBeNull();
        result.Success.Should().BeTrue();
        result.Data.Should().HaveCount(2);
        result.Data.First().CityName.Should().Be("Medellín");
    }

    [Fact]
    public async Task GetStatesByCountryAsync_ShouldHandleException()
    {
        _mockParametricRepository
            .Setup(x => x.GetStatesByCountryAsync(It.IsAny<int>()))
            .ThrowsAsync(new Exception("Database error"));

        var result = await _parametricService.GetStatesByCountryAsync(1);

        result.Should().NotBeNull();
        result.Success.Should().BeFalse();
        result.StatusCode.Should().Be(500);
        result.Errors.Should().Contain("Database error");
    }
}
