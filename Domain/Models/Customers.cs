namespace Domain.Models;

public class Customers
{
    public int CustomerId { get; set; }
    public string FullName { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Email { get; set; } = "";
}
