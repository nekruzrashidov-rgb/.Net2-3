using Domain.Models;
using Infrastructure.Dtos.CarDto;

namespace Infrastructure.Infrastructure;

public interface ICarService
{
    Task<bool> AddCar(Cars car);
    Task<List<GetCarsDto>> GetCarAsync();
    Task<bool> UpdateCar(Cars car);
    Task<bool> DeleteCar(int id);
}
