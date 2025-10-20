namespace EmployeeAPI.Models
{
    public class CartItem
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal SubTotal { get; set; }
        public bool IsCheckedOut { get; set; }

        public Customer Customer { get; set; }
        public Product Product { get; set; }
    }
}
