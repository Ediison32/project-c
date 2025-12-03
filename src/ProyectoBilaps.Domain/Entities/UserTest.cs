namespace ProyectoBilaps.Domain.Entities;

public class UserTest
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; }
    public int TestId { get; set; }
    public Test Test { get; set; }
    public int AttemptNumber { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Status { get; set; } = string.Empty;

    public string Results { get; set; } = string.Empty;
}