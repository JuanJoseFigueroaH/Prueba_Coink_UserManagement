using FluentAssertions;
using UserManagement.Domain.Exceptions;
using Xunit;

namespace UserManagement.Tests.Domain.Exceptions;

public class DomainExceptionTests
{
    [Fact]
    public void DomainException_ShouldCreateWithMessage()
    {
        var message = "Error de dominio";
        var exception = new DomainException(message);

        exception.Should().NotBeNull();
        exception.Message.Should().Be(message);
        exception.Should().BeAssignableTo<Exception>();
    }

    [Fact]
    public void DomainException_ShouldCreateWithMessageAndInnerException()
    {
        var message = "Error de dominio";
        var innerException = new Exception("Error interno");
        var exception = new DomainException(message, innerException);

        exception.Should().NotBeNull();
        exception.Message.Should().Be(message);
        exception.InnerException.Should().Be(innerException);
    }

    [Fact]
    public void DomainException_ShouldBeThrowable()
    {
        Action act = () => throw new DomainException("Test error");

        act.Should().Throw<DomainException>()
            .WithMessage("Test error");
    }
}
