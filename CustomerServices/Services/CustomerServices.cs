using CustomerServices.Entity;
using CustomerServices.Interfaces;
using CustomerServices.Repositories;

namespace CustomerServices.Services
{
    public class CustomerServices:ICustomerServices
    {
        private readonly ICustomerRepository _repo;
        public CustomerServices(ICustomerRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<Customer>> GetAllCustomerAsync()
        {
            return await _repo.GetAllAsync();
        }

        public async Task<Customer> AddCustomerAsync(Customer customer)
        {
            return await _repo.AddCustomerAsync(customer);
        }
        public async Task<Customer>GetByIdAsync(int id)
        {
            return await _repo.GetCustomerByIdAsync(id);
        }

    }
}
