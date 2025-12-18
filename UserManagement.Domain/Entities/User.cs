namespace UserManagement.Domain.Entities;

public class User
{
    public int UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public int CountryId { get; set; }
    public string CountryName { get; set; } = string.Empty;
    public int StateId { get; set; }
    public string StateName { get; set; } = string.Empty;
    public int CityId { get; set; }
    public string CityName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public bool Active { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public bool IsValid(out List<string> errors)
    {
        errors = new List<string>();

        if (string.IsNullOrWhiteSpace(Name))
            errors.Add("Name is required");

        if (string.IsNullOrWhiteSpace(Phone))
            errors.Add("Phone is required");

        if (string.IsNullOrWhiteSpace(Address))
            errors.Add("Address is required");

        if (CountryId <= 0)
            errors.Add("Country is required");

        if (StateId <= 0)
            errors.Add("State is required");

        if (CityId <= 0)
            errors.Add("City is required");

        return errors.Count == 0;
    }
}
