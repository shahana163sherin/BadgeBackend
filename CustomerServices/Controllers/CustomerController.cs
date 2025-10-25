using AutoMapper;
using CustomerServices.DTO;
using CustomerServices.Entity;
using CustomerServices.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CustomerServices.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerServices _service;
        private readonly IMapper _mapper;
        public CustomerController(ICustomerServices service,IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        [HttpGet]

        public async Task<IActionResult> GetAll()
        {
            var customers = await _service.GetAllCustomerAsync();
            return Ok(customers);
        }

        [HttpPost]

        public async Task<IActionResult> Add([FromBody] CustomerDTO dto)
        {
            var customer = _mapper.Map<Customer>(dto);
            var added = await _service.AddCustomerAsync(customer);
            return CreatedAtAction(nameof(GetById), new { id = added.Id }, added);
        }

        [HttpGet("{id}")]
        public  async Task<IActionResult> GetById(int id)
        {
            var byid=await _service.GetByIdAsync(id);
            if (byid == null) NotFound();
            var get = _mapper.Map<CustomerDTO>(byid);
            return Ok(byid);
        }
    }
}
