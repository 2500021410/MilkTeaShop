namespace MilkTeaShop.Models
{
    // Mot dong trong gio hang (luu trong Session, khong co bang trong DB)
    public class CartItem
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }

        public decimal Total
        {
            get { return Price * Quantity; }
        }
    }
}   