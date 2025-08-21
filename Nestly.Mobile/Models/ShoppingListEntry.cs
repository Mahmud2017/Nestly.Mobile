namespace Nestly.Mobile.Models
{
    public class ShoppingListEntry
    {
        public int Id { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; } = "";
        public DateTime AddedOn { get; set; }
    }
}
