using Dapper;
using Domain.Models;
using Infrastructure.Data;
using Infrastructure.Dtos.RentalsDto;
using Infrastructure.Infrastructure;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class RentalService(DataContext context, ILogger<RentalService> _logger) : IRentalService
{
    public async Task<bool> AddRental(Rentals rental)
    {
        try
        {
            await using var connection = context.GetConnection();
            await connection.OpenAsync();

            if (rental.CarId <= 0 || rental.CustomerId <= 0)
            {
                _logger.LogWarning("Invalid rental data. CarId and CustomerId must be greater than 0.");
                return false;
            }

            if (rental.StartDate >= rental.EndDate)
            {
                _logger.LogWarning("Invalid rental data. StartDate must be before EndDate.");
                return false;
            }


            const string checkSql = "select from rentals where CarId = @CarId and CustomerId = @CustomerId";
            var exists = await connection.ExecuteScalarAsync<int>(checkSql, rental);

            if (exists > 0)
            {
                _logger.LogWarning("Rental with this CarId and CustomerId already exists.");
                return false;
            }

            const string sql = @"insert into rentals (CarId, CustomerId, StartDate, EndDate, TotalCost) values (@CarId, @CustomerId, @StartDate, @EndDate, @TotalCost)";
            var result = await connection.ExecuteAsync(sql, rental);
            return true;

        }
        catch (System.Exception)
        {
            _logger.LogError("Error adding rental");
            return false;
        }
    }


    public async Task<bool> DeleteRental(int id)
    {
        try
        {
            await using var connection = context.GetConnection();
            await connection.OpenAsync();

            const string sql = "delete from rentals where RentalId = @RentalId";
            var result = await connection.ExecuteAsync(sql, new { RentalId = id });
            return true;

        }
        catch (System.Exception)
        {
            _logger.LogError("Error deleting rental with id {RentalId}", id);
            return false;
        }

    }


    public async Task<List<GetRentalDto>> GetRentalAsync()
    {
        try
        {
            await using var connection = context.GetConnection();
            await connection.OpenAsync();

            const string sql = "select RentalId, CarId, CustomerId, TotalCost from rentals";
            var rentals = await connection.QueryAsync<GetRentalDto>(sql);
            return rentals.ToList();

        }
        
        catch (System.Exception)
        {
            _logger.LogError("Error retrieving rentals");
            throw;
        }
    }

    public async Task<bool> UpdateRental(Rentals rental)
    {
        try
        {
            await using var connection = context.GetConnection();
            await connection.OpenAsync();

            if (rental.CarId <= 0 || rental.CustomerId <= 0)
            {
                _logger.LogWarning("Invalid rental data. CarId and CustomerId must be greater than 0.");
                return false;
            }

            if (rental.StartDate >= rental.EndDate)
            {
                _logger.LogWarning("Invalid rental data. StartDate must be before EndDate.");
                return false;
            }


            const string checkSql = "select from rentals where CarId = @CarId and CustomerId = @CustomerId";
            var exists = await connection.ExecuteScalarAsync<int>(checkSql, rental);

            if (exists > 0)
            {
                _logger.LogWarning("Rental with this CarId and CustomerId already exists.");
                return false;
            }

            const string sql = @"update rentals set CarId = @CarId, CustomerId = @CustomerId, StartDate = @StartDate, EndDate = @EndDate, TotalCost = @TotalCost where RentalId = @RentalId";
            var result = await connection.ExecuteAsync(sql, rental);
            return true;

        }
        catch (System.Exception)
        {
            _logger.LogError("Error updating rental");
            return false;
        }
    }

}
