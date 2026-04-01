using System.ComponentModel.DataAnnotations;

namespace BookshelfApi.DTOs.Auth;

public class GoogleLoginRequest
{
    [Required]
    public string IdToken { get; set; } = string.Empty;
}
