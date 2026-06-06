namespace Domain.Entities;

public class Dealer
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Address { get; set; }
    public required string Phone { get; set; }
    public required string Email { get; set; }
    public decimal Rating { get; set; }
    public int CityId { get; set; }
    
    public ICollection<Car> Cars { get; set; } = new List<Car>();
}