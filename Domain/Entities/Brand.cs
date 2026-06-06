namespace Domain.Entities;

public class Brand
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Country { get; set; }
    public required string LogoUrl { get; set; }
    public required string Description { get; set; }
    
    public ICollection<Car> Cars { get; set; } = new List<Car>();
}