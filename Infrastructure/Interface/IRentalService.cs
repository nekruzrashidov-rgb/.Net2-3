using Domain.Models;
using Infrastructure.Dtos.RentalsDto;

namespace Infrastructure.Infrastructure;

public interface IRentalService
{
    Task<bool> AddRental(Rentals rental);
    Task<List<GetRentalDto>> GetRentalAsync();
    Task<bool> UpdateRental(Rentals rental);
    Task<bool> DeleteRental(int id);
}
