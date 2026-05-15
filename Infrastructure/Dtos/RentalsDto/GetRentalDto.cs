namespace Infrastructure.Dtos.RentalsDto;

public class GetRentalDto
{
    public int RentalId { get; set; }
    public int CarId { get; set; }
    public int CustomerId { get; set; }
    public decimal TotalCost { get; set; } = 10.2m;
}
