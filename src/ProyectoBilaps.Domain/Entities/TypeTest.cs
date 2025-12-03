namespace ProyectoBilaps.Domain.Entities;

public class TypeTest
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public ICollection<Test> Tests { get; set; } = new List<Test>();
}