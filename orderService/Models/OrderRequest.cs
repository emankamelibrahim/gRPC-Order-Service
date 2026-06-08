namespace orderService.Models
{
    public class OrderRequest
    {
        public int OrderId { get; set; }
        public int CusId { get; set; }
        public List<OrderItem> Items { get; set; }
    }
}
