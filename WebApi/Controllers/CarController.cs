using Domain.Models;
using Infrastructure.Dtos.CarDto;
using Infrastructure.Infrastructure;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;
[ApiController]
[Route("api/(cars)")]
public class CarController
{
    private readonly ICarService _carService;
    public CarController(ICarService carService)
    {
        _carService = carService;
    }

    [HttpGet]
    public async Task<List<GetCarsDto>> GetCars()
    {
        return await _carService.GetCarAsync();
    }

    [HttpPost]
    public async Task<bool> AddCar(Cars car)
    {
        return await _carService.AddCar(car);
    }
    
    
    [HttpPut("{id}")]
    public async Task<bool> UpdateCar(int id, Cars car)
    {
        id = car.CarId;
        return await _carService.UpdateCar(car);
    }


    [HttpDelete]
    public async Task<bool> DeleteCar(int id)
    {
        return await _carService.DeleteCar(id);
    }
}
