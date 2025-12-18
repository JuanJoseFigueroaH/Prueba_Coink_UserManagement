using FluentAssertions;
using UserManagement.Domain.Entities;
using Xunit;

namespace UserManagement.Tests.Domain.Entities;

public class CountryTests
{
    [Fact]
    public void Country_ShouldCreateInstance_WithValidData()
    {
        var country = new Country
        {
            CountryId = 1,
            CountryName = "Colombia",
            IsoCode = "COL"
        };

        country.Should().NotBeNull();
        country.CountryId.Should().Be(1);
        country.CountryName.Should().Be("Colombia");
        country.IsoCode.Should().Be("COL");
    }

    [Theory]
    [InlineData(1, "Colombia", "COL")]
    [InlineData(2, "México", "MEX")]
    [InlineData(3, "Argentina", "ARG")]
    public void Country_ShouldAcceptMultipleValues(int id, string name, string isoCode)
    {
        var country = new Country
        {
            CountryId = id,
            CountryName = name,
            IsoCode = isoCode
        };

        country.CountryId.Should().Be(id);
        country.CountryName.Should().Be(name);
        country.IsoCode.Should().Be(isoCode);
    }
}
