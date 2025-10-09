namespace Kiosk.Wpf.Models
{
    public class FittingCatalogItem
    {
        public string[] stdOptions { get; set; } = new string[0];
        public string[] endTypeOptions { get; set; } = new string[0];
    }

    public class FittingRequestItem
    {
        public string Category { get; set; } = string.Empty;
        public string Std { get; set; } = string.Empty;
        public string EndType { get; set; } = string.Empty;
        public string DN { get; set; } = string.Empty;
        public string NPS { get; set; } = string.Empty;
        public string Sch { get; set; } = string.Empty;
        public string Thickness { get; set; } = string.Empty;
        public string Material { get; set; } = string.Empty;
        public string Rating { get; set; } = string.Empty;
        public string Desc { get; set; } = string.Empty;
        public int Qty { get; set; }
        public string Site { get; set; } = string.Empty;
        public string LineNum { get; set; } = string.Empty;
        public string DwgNo { get; set; } = string.Empty;
        public System.DateTime? NeededDate { get; set; }
        public string Requester { get; set; } = string.Empty;
        public string Priority { get; set; } = "Normal";
    }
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

    public class FittingSubmitRequest
    {
        public FittingRequestItem[] items { get; set; } = System.Array.Empty<FittingRequestItem>();
    }

    public class FittingSubmitResponse
    {
        public string batch_id { get; set; } = string.Empty;
        public int count { get; set; }
        public string export_csv { get; set; } = string.Empty;
    }

    public class AuthLoginResponse
    {
        public string access_token { get; set; } = string.Empty;
        public string token_type { get; set; } = "bearer";
        public string username { get; set; } = string.Empty;
    }
}
