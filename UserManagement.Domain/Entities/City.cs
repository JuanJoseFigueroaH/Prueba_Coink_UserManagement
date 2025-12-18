namespace UserManagement.Domain.Entities;

public class City
{
    public int CityId { get; set; }
    public int StateId { get; set; }
    public string CityName { get; set; } = string.Empty;
    public string? CityCode { get; set; }
    public bool Active { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
