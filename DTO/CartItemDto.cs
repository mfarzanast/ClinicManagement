namespace EmployeeAPI.DTO
{
    public class CartItemDto
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal SubTotal { get; set; }
        public bool IsCheckedOut { get; set; }
    }
}
