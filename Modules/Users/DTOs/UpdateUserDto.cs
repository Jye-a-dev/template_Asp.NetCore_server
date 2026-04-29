using System.ComponentModel.DataAnnotations;

namespace server.Modules.Users.DTOs;

public sealed class UpdateUserDto
{
    [Required]
    [StringLength(150, MinimumLength = 2)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(255)]
    public string Email { get; set; } = string.Empty;
}
