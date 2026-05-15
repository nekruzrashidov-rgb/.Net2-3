using Domain.Models;
using Infrastructure.Dtos.CustomerDto;

namespace Infrastructure.Infrastructure;

public interface ICustomerService
{
    Task<bool> AddCustomer(Customers customer);
    Task<List<GetCustomerDto>> GetCustomerAsync();
    Task<bool> UpdateCustomer(Customers customer);
    Task<bool> DeleteCustomer(int id);
}
