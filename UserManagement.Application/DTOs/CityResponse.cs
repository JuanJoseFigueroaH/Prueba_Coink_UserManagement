namespace UserManagement.Application.DTOs;

public class CityResponse
{
    public int CityId { get; set; }
    public string CityName { get; set; } = string.Empty;
    public string? CityCode { get; set; }
}
