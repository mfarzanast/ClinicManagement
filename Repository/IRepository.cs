using EmployeeAPI.Models;

namespace EmployeeAPI
{
    public interface IRepository
    {
        // Customer
        Task<IEnumerable<Customer>> GetAllCustomersAsync();
        Task<Customer?> GetCustomerByIdAsync(int id);
        Task AddCustomerAsync(Customer customer);

        // Product
        Task<IEnumerable<Product>> GetAllProductsAsync();
        Task<Product?> GetProductByIdAsync(int id);
        Task AddProductAsync(Product product);

        // Cart
        Task<IEnumerable<CartItem>> GetCustomerCartAsync(int customerId);
        Task AddToCartAsync(int customerId, int productId, int quantity);
        Task CheckoutAsync(int customerId);

        Task SaveAsync();
    }
}
