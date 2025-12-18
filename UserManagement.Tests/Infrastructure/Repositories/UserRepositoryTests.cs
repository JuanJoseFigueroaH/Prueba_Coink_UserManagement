using FluentAssertions;
using Moq;
using System.Data;
using UserManagement.Domain.Interfaces;
using UserManagement.Infrastructure.Data;
using UserManagement.Infrastructure.Repositories;
using Xunit;

namespace UserManagement.Tests.Infrastructure.Repositories;

public class UserRepositoryTests
{
    private readonly Mock<IDbConnectionFactory> _mockConnectionFactory;
    private readonly UserRepository _userRepository;

    public UserRepositoryTests()
    {
        _mockConnectionFactory = new Mock<IDbConnectionFactory>();
        _userRepository = new UserRepository(_mockConnectionFactory.Object);
    }

    [Fact]
    public void UserRepository_ShouldThrowException_WhenConnectionFactoryIsNull()
    {
        Action act = () => new UserRepository(null!);

        act.Should().Throw<ArgumentNullException>()
            .WithParameterName("connectionFactory");
    }

    [Fact]
    public void UserRepository_ShouldCreateInstance_WithValidConnectionFactory()
    {
        var repository = new UserRepository(_mockConnectionFactory.Object);

        repository.Should().NotBeNull();
        repository.Should().BeAssignableTo<IUserRepository>();
    }
}
