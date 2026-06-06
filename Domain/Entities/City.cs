namespace Domain.Entities;

public class City
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Region { get; set; }
    public required string Country { get; set; }
    
    public ICollection<Dealer> Dealers { get; set; } = new List<Dealer>();
}