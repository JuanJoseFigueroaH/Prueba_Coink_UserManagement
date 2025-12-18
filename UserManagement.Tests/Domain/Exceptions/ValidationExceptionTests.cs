using FluentAssertions;
using UserManagement.Domain.Exceptions;
using Xunit;

namespace UserManagement.Tests.Domain.Exceptions;

public class ValidationExceptionTests
{
    [Fact]
    public void ValidationException_ShouldCreateWithMessage()
    {
        var message = "Error de validación";
        var exception = new ValidationException(message);

        exception.Should().NotBeNull();
        exception.Message.Should().Be(message);
        exception.Should().BeAssignableTo<DomainException>();
    }

    [Fact]
    public void ValidationException_ShouldCreateWithListOfErrors()
    {
        var errors = new List<string> { "Error 1", "Error 2", "Error 3" };
        var exception = new ValidationException(errors);

        exception.Should().NotBeNull();
        exception.Errors.Should().HaveCount(3);
        exception.Errors.Should().Contain("Error 1");
        exception.Errors.Should().Contain("Error 2");
    }

    [Fact]
    public void ValidationException_ShouldBeThrowable()
    {
        Action act = () => throw new ValidationException("Validation failed");

        act.Should().Throw<ValidationException>()
            .WithMessage("Validation failed");
    }

    [Theory]
    [InlineData("El nombre es requerido")]
    [InlineData("El teléfono es inválido")]
    [InlineData("La dirección es obligatoria")]
    public void ValidationException_ShouldAcceptDifferentMessages(string message)
    {
        var exception = new ValidationException(message);

        exception.Message.Should().Be(message);
    }
}
