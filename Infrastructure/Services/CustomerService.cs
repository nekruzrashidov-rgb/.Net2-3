using Domain.Models;
using Infrastructure.Dtos.CustomerDto;
using Infrastructure.Infrastructure;
using Dapper;
using Infrastructure.Data;
using Microsoft.Extensions.Logging;


namespace Infrastructure.Services;

public class CustomerService(DataContext context,  ILogger<CustomerService> _logger) : ICustomerService
{
    public async Task<bool> AddCustomer(Customers customer)
    {
        try
        {
            await using var connection = context.GetConnection();
            await connection.OpenAsync();

            if (string.IsNullOrEmpty(customer.FullName) || string.IsNullOrEmpty(customer.Email) || string.IsNullOrEmpty(customer.Phone) || string.IsNullOrWhiteSpace(customer.Email))
            {
                _logger.LogWarning("Invalid customer data. FullName, Email, and Phone cannot be null or empty.");
                return false;
            }  

            const string checkSql = "select from customers where Email = @Email or Phone = @Phone"; 
            var exists = await connection.ExecuteScalarAsync<int>(checkSql, customer);

            if (exists > 0)
            {
                _logger.LogWarning("Customer with this Email or Phone already exists.");
                return false;
            }

            const string sql = @"insert into customers (FullName, Email, Phone) values (@FullName, @Email, @Phone)";
            var result = await connection.ExecuteAsync(sql, customer);
            return true;


        }


        catch (System.Exception)
        {
            _logger.LogError("Error adding customer with email {Email}", customer.Email);
            return false;
        }
    }

    public async Task<bool> DeleteCustomer(int id)
    {
        try
        {
            await using var connection = context.GetConnection();
            await connection.OpenAsync();

            const string sql = "delete from customers where CustomerId = @CustomerId";
            var result = await connection.ExecuteAsync(sql, new { CustomerId = id });
            return true;
        }
        catch (System.Exception)
        {
            _logger.LogError("Error deleting customer with id {CustomerId}", id);
            throw;
        }
    }

    public async Task<List<GetCustomerDto>> GetCustomerAsync()
    {
        try
        {
            await using var connection = context.GetConnection();
            await connection.OpenAsync();

            const string sql = "select CustomerId, FullName from customers";
            var customers = await connection.QueryAsync<GetCustomerDto>(sql);
            return customers.ToList();
        }


        catch (System.Exception)
        {
            _logger.LogError("Error retrieving customers");
            return new List<GetCustomerDto>();
        }
    }

    public async Task<bool> UpdateCustomer(Customers customer)
    {
        try
        {
            await using var connection = context.GetConnection();
            await connection.OpenAsync();

            
            if (string.IsNullOrEmpty(customer.FullName) || string.IsNullOrEmpty(customer.Email) || string.IsNullOrEmpty(customer.Phone) || string.IsNullOrWhiteSpace(customer.Email))
            {
                _logger.LogWarning("Invalid customer data. FullName, Email, and Phone cannot be null or empty.");
                return false;
            }  


            const string checkSql = "select from customers where Email = @Email or Phone = @Phone"; 
            var exists = await connection.ExecuteScalarAsync<int>(checkSql, customer);


            if (exists > 0)
            {
                _logger.LogWarning("Customer with this Email or Phone already exists.");
                return false;
            }

            const string sql = @"update customers set FullName = @FullName, Email = @Email, Phone = @Phone where CustomerId = @CustomerId";
            var result = await connection.ExecuteAsync(sql, customer);
            return true;

        }
        catch (System.Exception)
        {
            _logger.LogError("Error updating customer with id {CustomerId}", customer.CustomerId);
            throw;
        }
    }

}
