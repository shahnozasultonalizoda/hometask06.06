namespace Domain.Entities;

public class Car
{
        public int Id { get; set; }
        public required string Brand { get; set; }
        public required string Model { get; set; }
        public int Year { get; set; }
        public decimal Price { get; set; }
        public int Mileage { get; set; }
        public required string Color { get; set; }
        public required string FuelType { get; set; }
        public required string Transmission { get; set; }
        public int DealerId { get; set; }
        public bool IsAvailable { get; set; }
        public required string Description { get; set; }
        public int BrandId { get; set; }
}