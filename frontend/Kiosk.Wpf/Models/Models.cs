namespace Kiosk.Wpf.Models
{
    public class MenuItem
    {
        public string name { get; set; } = string.Empty;
        public decimal price { get; set; }
        public int quantity { get; set; }
    }

    public class OrderItem
    {
        public string name { get; set; } = string.Empty;
        public int quantity { get; set; }
    }

    public class CreateOrderRequest
    {
        public OrderItem[] items { get; set; } = new OrderItem[0];
    }

    public class CreateOrderResponse
    {
        public string order_id { get; set; } = string.Empty;
        public decimal total { get; set; }
    }
}
