namespace UserManagement.Application.DTOs;

public class StateResponse
{
    public int StateId { get; set; }
    public string StateName { get; set; } = string.Empty;
    public string? StateCode { get; set; }
}
