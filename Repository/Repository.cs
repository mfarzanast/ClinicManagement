using EmployeeAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeAPI
{
    public class Repository : IRepository
    {
        private readonly AppDbContext _context;

        public Repository(AppDbContext context)
        {
            _context = context;
        }

        // ---------------- CUSTOMER ----------------
        public async Task<IEnumerable<Customer>> GetAllCustomersAsync()
            => await _context.Customers.ToListAsync();

        public async Task<Customer?> GetCustomerByIdAsync(int id)
            => await _context.Customers.FindAsync(id);

        public async Task AddCustomerAsync(Customer customer)
        {
            await _context.Customers.AddAsync(customer);
        }

        // ---------------- PRODUCT ----------------
        public async Task<IEnumerable<Product>> GetAllProductsAsync()
            => await _context.Products.ToListAsync();

        public async Task<Product?> GetProductByIdAsync(int id)
            => await _context.Products.FindAsync(id);

        public async Task AddProductAsync(Product product)
        {
            await _context.Products.AddAsync(product);
        }

        // ---------------- CART ----------------
        public async Task<IEnumerable<CartItem>> GetCustomerCartAsync(int customerId)
            => await _context.CartItems
                .Include(c => c.Product)
                .Where(c => c.CustomerId == customerId && !c.IsCheckedOut)
                .ToListAsync();

        public async Task AddToCartAsync(int customerId, int productId, int quantity)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product == null)
                throw new Exception("Product not found");

            var cartItem = new CartItem
            {
                CustomerId = customerId,
                ProductId = productId,
                Quantity = quantity,
                SubTotal = product.Price * quantity,
                IsCheckedOut= false,
               

            };

            await _context.CartItems.AddAsync(cartItem);
        }

        public async Task CheckoutAsync(int customerId)
        {
            var cartItems = await _context.CartItems
                .Where(c => c.CustomerId == customerId && !c.IsCheckedOut)
                .ToListAsync();

            foreach (var item in cartItems)
                item.IsCheckedOut = true;
        }

        // ---------------- SAVE ----------------
        public async Task SaveAsync() => await _context.SaveChangesAsync();
    }
}
