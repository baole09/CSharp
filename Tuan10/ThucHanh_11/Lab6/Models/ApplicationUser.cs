using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace StoreLab.Models;

public class ApplicationUser : IdentityUser
{
    [Required, StringLength(50)] public string FirstName { get; set; } = "";
    [Required, StringLength(50)] public string LastName { get; set; } = "";
    [StringLength(200)] public string? Address { get; set; }
    [Range(16, 120)] public int Age { get; set; }
}
