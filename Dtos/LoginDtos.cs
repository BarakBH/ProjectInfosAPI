using System.ComponentModel.DataAnnotations;

namespace ProjectInfos.Api.Dtos
{
    public class LoginRequest
    {
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Email must be a valid address.")]
        [MaxLength(100, ErrorMessage = "Email is too long.")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Password is required.")]
        [MinLength(8, ErrorMessage = "Password must be at least 8 chars.")]
        [MaxLength(100, ErrorMessage = "Password is too long.")]
        [RegularExpression(@"^(?=.*[A-Z])(?=.*\d).+$",
            ErrorMessage = "Password must contain at least one uppercase letter and one digit.")]
        public string Password { get; set; } = "";
    }
}


public class LoginResponse
{
    public string Token { get; set; } = "";
    public PersonalDetails PersonalDetails { get; set; } = new();
}

public class PersonalDetails
{
    public string Name { get; set; } = "";
    public string Team { get; set; } = "";
    public string JoinedAt { get; set; } = "";
    public string Avatar { get; set; } = "";
}
