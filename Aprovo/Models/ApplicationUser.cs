using Microsoft.AspNetCore.Identity;

namespace Aprovo.Models;

public class ApplicationUser : IdentityUser
{
    // Custom fields
    public string? FullName { get; set; }
}
