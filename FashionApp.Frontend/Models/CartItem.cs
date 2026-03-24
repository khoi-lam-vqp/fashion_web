namespace FashionApp.Frontend.Models
{
    public class CartItem
    {
        public int ProductId { get; set; }
        public int VariantId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public string Size { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string ImageUrl { get; set; } = string.Empty;

        public decimal Total => Price * Quantity;
    }
}
