using Dapper;
using Domain.Models;
using Infrastructure.Data;
using Infrastructure.Dtos.CarDto;
using Infrastructure.Infrastructure;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class CarService(DataContext context, ILogger<CarService> _logger) : ICarService
{
    public async Task<bool> AddCar(Cars car)
    {
        try
        {
            using var connection = context.GetConnection();
            await connection.OpenAsync();

            if (string.IsNullOrEmpty(car.Model) || string.IsNullOrEmpty(car.Manufacturer) || car.Year <= 0 || car.PricePerDay <= 0)
            {
                System.Console.WriteLine("Invalid car data. Model, Manufacturer cannot be null or empty. Year and PricePerDay must be greater than 0.");
                return false;
            }

            const string checkSql = "select from cars where Model = @Model and Manufacturer = @Manufacturer";
            var exists = await connection.ExecuteScalarAsync<int>(checkSql, car);

            if (exists > 0)
            {
                System.Console.WriteLine("Car with this Model or Manufacturer already exists.");
                _logger.LogWarning("Car with this Model and Manufacturer already exists.");
                return false;
            }

            const string sql = @"insert into cars (Model, Manufacturer, Year, PricePerDay) values (@Model, @Manufacturer, @Year, @PricePerDay)";
            var result = await connection.ExecuteAsync(sql, car);
            return true;
        }


        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding car");
            return false;
        }
    }


    public async Task<bool> DeleteCar(int id)
    {
        try
        {
            await using var connection = context.GetConnection();
            await connection.OpenAsync();

            const string sql = "delete from cars where CarId = @CarId";
            var result = await connection.ExecuteAsync(sql, new { CarId = id });
            return true;

        }
        catch (System.Exception)
        {
            _logger.LogError("Error deleting car with id {CarId}", id);
            return false;
        }
    }

    public async Task<List<GetCarsDto>> GetCarAsync()
    {
        
        try
        {
            using var connection = context.GetConnection();
            connection.Open();

            const string sql = "select CarId, Model, Year, PricePerDay from cars";
            var cars = connection.Query<GetCarsDto>(sql).ToList();
            return await Task.FromResult(cars);
        }


        catch (System.Exception)
        {
            _logger.LogError("Error retrieving cars");
            return new List<GetCarsDto>();
        }
    }

    public async Task<bool> UpdateCar(Cars car)
    {
        try
        {
            using var connection = context.GetConnection();
            await connection.OpenAsync();

            
            if (string.IsNullOrEmpty(car.Model) || string.IsNullOrEmpty(car.Manufacturer) || car.Year <= 0 || car.PricePerDay <= 0)
            {
                System.Console.WriteLine("Invalid car data. Model, Manufacturer cannot be null or empty. Year and PricePerDay must be greater than 0.");
                return false;
            }

            const string checkSql = "select from cars where Model = @Model and Manufacturer = @Manufacturer";
            var exists = await connection.ExecuteScalarAsync<int>(checkSql, car);

            if (exists > 0)
            {
                System.Console.WriteLine("Car with this Model or Manufacturer already exists.");
                _logger.LogWarning("Car with this Model and Manufacturer already exists.");
                return false;
            }


            const string sql = @"update cars set Model = @Model, Manufacturer = @Manufacturer, Year = @Year, PricePerDay = @PricePerDay where CarId = @CarId";
            var result = await connection.ExecuteAsync(sql, car);
            return true;
        }
        catch (System.Exception)
        {
            _logger.LogWarning("Error updating car with id {CarId}", car.CarId);
            return false;
        }
    }

}
