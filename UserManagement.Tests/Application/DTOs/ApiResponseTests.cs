using FluentAssertions;
using UserManagement.Application.DTOs;
using Xunit;

namespace UserManagement.Tests.Application.DTOs;

public class ApiResponseTests
{
    [Fact]
    public void ApiResponse_ShouldCreateSuccessResponse()
    {
        var data = "Test Data";
        var response = new ApiResponse<string>
        {
            Success = true,
            Message = "Operación exitosa",
            Data = data,
            StatusCode = 200
        };

        response.Should().NotBeNull();
        response.Success.Should().BeTrue();
        response.Message.Should().Be("Operación exitosa");
        response.Data.Should().Be(data);
        response.StatusCode.Should().Be(200);
        response.Errors.Should().BeNull();
    }

    [Fact]
    public void ApiResponse_ShouldCreateErrorResponse()
    {
        var errors = new List<string> { "Error 1", "Error 2" };
        var response = new ApiResponse<string>
        {
            Success = false,
            Message = "Operación fallida",
            Data = null,
            StatusCode = 400,
            Errors = errors
        };

        response.Should().NotBeNull();
        response.Success.Should().BeFalse();
        response.Message.Should().Be("Operación fallida");
        response.Data.Should().BeNull();
        response.StatusCode.Should().Be(400);
        response.Errors.Should().HaveCount(2);
    }

    [Fact]
    public void ApiResponse_ShouldHandleGenericTypes()
    {
        var intResponse = new ApiResponse<int>
        {
            Success = true,
            Data = 42,
            StatusCode = 200
        };

        var listResponse = new ApiResponse<List<string>>
        {
            Success = true,
            Data = new List<string> { "Item1", "Item2" },
            StatusCode = 200
        };

        intResponse.Data.Should().Be(42);
        listResponse.Data.Should().HaveCount(2);
    }
}
