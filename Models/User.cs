using System.ComponentModel.DataAnnotations;

namespace CSMS.Models;

public class User
{
    [Key]
    public Guid UserId { get; set; }

    [Required]
    [StringLength(100)]
    public string Username { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty; // In a real app, store hashed password

    [Required]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    public string Role { get; set; } = "User"; // Admin, User, etc.

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
