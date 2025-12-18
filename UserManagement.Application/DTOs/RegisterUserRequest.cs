using System.ComponentModel.DataAnnotations;

namespace UserManagement.Application.DTOs;

public class RegisterUserRequest
{
    [Required(ErrorMessage = "Name is required")]
    [StringLength(200, MinimumLength = 3, ErrorMessage = "Name must be between 3 and 200 characters")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone is required")]
    [StringLength(20, MinimumLength = 7, ErrorMessage = "Phone must be between 7 and 20 characters")]
    [RegularExpression(@"^[\d\s\+\-\(\)]+$", ErrorMessage = "Phone can only contain numbers and characters: + - ( ) spaces")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Country is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Must select a valid country")]
    public int CountryId { get; set; }

    [Required(ErrorMessage = "State is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Must select a valid state")]
    public int StateId { get; set; }

    [Required(ErrorMessage = "City is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Must select a valid city")]
    public int CityId { get; set; }

    [Required(ErrorMessage = "Address is required")]
    [StringLength(500, MinimumLength = 5, ErrorMessage = "Address must be between 5 and 500 characters")]
    public string Address { get; set; } = string.Empty;
}
