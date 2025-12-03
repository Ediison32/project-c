namespace ProyectoBilaps.Application.DTOs
{
    public class UserRegisterResponseDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Document { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Topy { get; set; } = string.Empty;

        public bool Status { get; set; }
        public List<string> Roles { get; set; } 
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}