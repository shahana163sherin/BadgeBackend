using AutoMapper;
using CustomerServices.DTO;
using CustomerServices.Entity;

namespace CustomerServices.AutoMapper
{
    public class CustomerProfile:Profile
    {
       public  CustomerProfile() {
            CreateMap<Customer, CustomerDTO>().ReverseMap();
        }

        
    }
}
