namespace Domain.Models;

public class Cars
{
    public int CarId { get; set; }
    public string Model { get; set; } = "";
    public string Manufacturer { get; set; } = "";
    public int Year { get; set; }
    public decimal PricePerDay { get; set; } = 10.2m;
}
