using System.ComponentModel.DataAnnotations;

public class RegisterDto
{
    [Required]
    public string Name { get; set; }= string.Empty;
    [Required]
    public string LastName { get; set; }= string.Empty;
    [Required]
    public string Document { get; set; }= string.Empty;
    [Required]
    [EmailAddress]
    public string Email { get; set; }= string.Empty;
    [Required]
    public string Password { get; set; } 

    public int RoleId { get; set; } 
}