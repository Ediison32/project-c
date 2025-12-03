namespace ProyectoBilaps.Domain.Entities;

public class Test
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public int TypeTestId { get; set; }
    public TypeTest TypeTest { get; set; }

    public ICollection<UserTest> UserTests { get; set; } = new List<UserTest>();
}