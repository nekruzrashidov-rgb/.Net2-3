using Domain.Models;
using Infrastructure.Dtos.CarDto;
using Infrastructure.Dtos.RentalsDto;
using Infrastructure.Infrastructure;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;
[ApiController]
[Route("api/(rentals)")]
public class RentalsController
{
    private readonly IRentalService _rentalService;
    public RentalsController(IRentalService rentalService)
    {
        _rentalService = rentalService;
    }

    [HttpGet]
    public async Task<List<GetRentalDto>> GetRental()
    {
        return await _rentalService.GetRentalAsync();
    }

    [HttpPost]
    public async Task<bool> AddRental(Rentals rental)
    {
        return await _rentalService.AddRental(rental);
    }


    [HttpPut("{id}")]
    public async Task<bool> UpdateRental(int id, Rentals rental)
    {
        id = rental.RentalId;
        return await _rentalService.UpdateRental(rental);
    }

    [HttpDelete]
    public async Task<bool> DeleteRental(int id)
    {
        return await _rentalService.DeleteRental(id);
    }
}
