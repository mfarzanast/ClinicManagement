using EmployeeAPI.DTO;
using EmployeeAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShopController : ControllerBase
    {
        private readonly IRepository _repository;

        public ShopController(IRepository repository)
        {
            _repository = repository;
        }

        [HttpGet("customers")]
        public async Task<IActionResult> GetCustomers()
        {
            var customers = await _repository.GetAllCustomersAsync();
            return Ok(customers);
        }

        [HttpPost("customer")]
        public async Task<IActionResult> AddCustomer(CustomerDto dto)
        {
            var customer = new Customer
            {
                Name = dto.Name,
                Email = dto.Email,
                Contact = dto.Contact,
                City = dto.City,
                Address = dto.Address,
                CartItems = null
            };
            await _repository.AddCustomerAsync(customer);
            await _repository.SaveAsync();
            return Ok("Customer added successfully");
        }

        [HttpGet("products")]
        public async Task<IActionResult> GetProducts()
        {
            var products = await _repository.GetAllProductsAsync();
            return Ok(products);
        }

        [HttpPost("product")]
        public async Task<IActionResult> AddProduct(ProductDto dto)
        {
            var product = new Product { Name = dto.Name, Price = dto.Price };
            await _repository.AddProductAsync(product);
            await _repository.SaveAsync();
            return Ok("Product added successfully");
        }

        [HttpPost("cart/add")]
        public async Task<IActionResult> AddToCart(int customerId, int productId, int quantity)
        {
            await _repository.AddToCartAsync(customerId, productId, quantity);
            await _repository.SaveAsync();
            return Ok("Product added to cart.");
        }

        [HttpGet("cart/{customerId}")]
        public async Task<IActionResult> GetCart(int customerId)
        {
            var cart = await _repository.GetCustomerCartAsync(customerId);
            return Ok(cart);
        }

        [HttpPost("checkout/{customerId}")]
        public async Task<IActionResult> Checkout(int customerId)
        {
            await _repository.CheckoutAsync(customerId);
            await _repository.SaveAsync();
            return Ok("Checkout complete!");
        }
    }
}