using FluentAssertions;
using Moq;
using UserManagement.Domain.Interfaces;
using UserManagement.Infrastructure.Data;
using UserManagement.Infrastructure.Repositories;
using Xunit;

namespace UserManagement.Tests.Infrastructure.Repositories;

public class ParametricRepositoryTests
{
    private readonly Mock<IDbConnectionFactory> _mockConnectionFactory;
    private readonly ParametricRepository _parametricRepository;

    public ParametricRepositoryTests()
    {
        _mockConnectionFactory = new Mock<IDbConnectionFactory>();
        _parametricRepository = new ParametricRepository(_mockConnectionFactory.Object);
    }

    [Fact]
    public void ParametricRepository_ShouldThrowException_WhenConnectionFactoryIsNull()
    {
        Action act = () => new ParametricRepository(null!);

        act.Should().Throw<ArgumentNullException>()
            .WithParameterName("connectionFactory");
    }

    [Fact]
    public void ParametricRepository_ShouldCreateInstance_WithValidConnectionFactory()
    {
        var repository = new ParametricRepository(_mockConnectionFactory.Object);

        repository.Should().NotBeNull();
        repository.Should().BeAssignableTo<IParametricRepository>();
    }
}
