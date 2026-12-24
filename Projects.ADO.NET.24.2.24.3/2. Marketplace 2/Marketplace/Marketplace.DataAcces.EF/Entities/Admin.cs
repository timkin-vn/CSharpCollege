namespace Marketplace.DataAcces.EF.Entities
{
    public class ProductImage
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string Path { get; set; } = string.Empty;
        public bool IsMain { get; set; }
        public int SortOrder { get; set; }
        public Product Product { get; set; } = null!;
    }

    public class ProductCharacteristic
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
        public int SortOrder { get; set; }
        public Product Product { get; set; } = null!;
    }

    public class CartItem
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public int ProductId { get; set; }
        public decimal Price { get; set; }
        public int Count { get; set; }
        public DateTime AddedAt { get; set; }
        public Client Client { get; set; } = null!;
        public Product Product { get; set; } = null!;
    }

    public class CartPriceHistory
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public int ProductId { get; set; }
        public decimal OldPrice { get; set; }
        public decimal NewPrice { get; set; }
        public DateTime Date { get; set; }
        public Client Client { get; set; } = null!;
        public Product Product { get; set; } = null!;
    }
}
