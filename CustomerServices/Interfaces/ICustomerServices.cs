using CustomerServices.Entity;

namespace CustomerServices.Interfaces
{
    public interface ICustomerServices
    {
        Task<List<Customer>> GetAllCustomerAsync();
        Task<Customer> AddCustomerAsync(Customer customer);
        Task<Customer> GetByIdAsync(int id);
    }
}
