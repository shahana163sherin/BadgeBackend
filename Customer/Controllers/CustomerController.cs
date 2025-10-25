using Customer.DTO;
using Microsoft.AspNetCore.Mvc;

namespace Customer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerController:ControllerBase
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;
        public CustomerController(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _baseUrl = configuration["CustomerServiceApi:BaseUrl"];
        }

        [HttpGet("GetAll")]

        public async Task <IActionResult> GetAll()
        {
            var customers = await _httpClient.GetFromJsonAsync<List<CusomerDTO>>($"{_baseUrl}/GetAll");
            return Ok(customers);
        }

        [HttpPost("Add")]
        public async Task<IActionResult> Add([FromBody] CusomerDTO customer)
        {
            var response = await _httpClient.PostAsJsonAsync($"{_baseUrl}/Add", customer);
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadFromJsonAsync<object>();
            return CreatedAtAction(nameof(GetAll), new { }, result);
        }
        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var customer = await _httpClient.GetFromJsonAsync<CusomerDTO>($"{_baseUrl}/GetById/{id}");
            if (customer == null) return NotFound();
            return Ok(customer);
        }
    }
}
