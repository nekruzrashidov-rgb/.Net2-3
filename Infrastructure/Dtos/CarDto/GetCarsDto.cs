namespace Infrastructure.Dtos.CarDto;

public class GetCarsDto
{
    public int CarId { get; set; }
    public string Model { get; set; } = "";
    public int Year { get; set; }
    public decimal PricePerDay { get; set; } = 10.2m;
}
