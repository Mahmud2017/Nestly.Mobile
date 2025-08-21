namespace Nestly.Mobile.Models
{
    public class Item
    {
        public int? Id { get; set; }
        public string Name { get; set; } = "";
        public string Type { get; set; } = "Inventory"; // Inventory | Stored
        public int? Quantity { get; set; }
        public int? MinQuantity { get; set; }
        public string? Location { get; set; }
    }
}
