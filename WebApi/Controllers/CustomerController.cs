using Domain.Models;
using Infrastructure.Dtos.CarDto;
using Infrastructure.Dtos.CustomerDto;
using Infrastructure.Infrastructure;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;
[ApiController]
[Route("api/(customers)")]
public class CustomerController
{
    private readonly ICustomerService _customerService;
    public CustomerController(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    [HttpGet]
    public async Task<List<GetCustomerDto>> GetCustomers()
    {
        return await _customerService.GetCustomerAsync();
    }


    [HttpPost]
    public async Task<bool> AddCustomer(Customers customer  )
    {
        return await _customerService.AddCustomer(customer);
    }


    [HttpPut("{id}")]
    public async Task<bool> UpdateCustomer(int id, Customers customer)
    {
        id = customer.CustomerId;
        return await _customerService.UpdateCustomer(customer);
    }

    [HttpDelete]
    public async Task<bool> DeleteCustomer(int id)
    {
        return await _customerService.DeleteCustomer(id);
    }
}
