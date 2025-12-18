using FluentAssertions;
using UserManagement.Domain.Entities;
using Xunit;

namespace UserManagement.Tests.Domain.Entities;

public class UserTests
{
    [Fact]
    public void User_ShouldCreateInstance_WithValidData()
    {
        var user = new User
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
            Address = "Calle 123 #45-67",
            Active = true,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now
        };

        user.Should().NotBeNull();
        user.UserId.Should().Be(1);
        user.Name.Should().Be("Juan Pérez");
        user.Phone.Should().Be("3001234567");
        user.Active.Should().BeTrue();
    }

    [Fact]
    public void User_ShouldHaveCorrectProperties()
    {
        var user = new User();

        user.Should().NotBeNull();
        user.Should().BeAssignableTo<User>();
        typeof(User).Should().HaveProperty<int>("UserId");
        typeof(User).Should().HaveProperty<string>("Name");
        typeof(User).Should().HaveProperty<string>("Phone");
        typeof(User).Should().HaveProperty<string>("Address");
    }
}
