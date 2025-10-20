namespace EmployeeAPI.Models
{
    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Contact { get; set; } = string.Empty;


        public string Address { get; set; } = string.Empty;
        public string City { get; set; }

       
        public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
    }
}
