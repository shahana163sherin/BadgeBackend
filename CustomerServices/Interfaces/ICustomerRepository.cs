using CustomerServices.Entity;

namespace CustomerServices.Interfaces
{
    public interface ICustomerRepository
    {
        Task<List<Customer>>GetAllAsync();
        Task<Customer> AddCustomerAsync(Customer customer);
        Task<Customer> GetCustomerByIdAsync(int id);
    }
}
