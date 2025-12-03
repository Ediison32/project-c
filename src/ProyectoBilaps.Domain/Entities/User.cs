using Microsoft.VisualBasic;

namespace ProyectoBilaps.Domain.Entities
{
    public class User : Person
    {
        public int Id { get; set; }
        public bool Status { get; set; }
        public string PasswordHash { get; set; } = string.Empty;
        
        public string? RefreshToken { get; set; }
   
        public DateTime? RefreshTokenExpire { get; set; }
        public int RoleId { get; set; }
       
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        
        // public string? PasswordResetToken { get; set; }
        // public DateTime? PasswordResetExpiration { get; set; }
        public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
        public ICollection<UserTest> UserTests { get; set; } = new List<UserTest>();
    }
}