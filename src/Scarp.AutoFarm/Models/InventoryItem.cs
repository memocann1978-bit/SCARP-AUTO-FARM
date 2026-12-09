namespace Scarp.AutoFarm.Models;

public sealed class InventoryItem
{
    public string Name { get; set; } = "";
    public int Quantity { get; set; }
    public int MinimumQuantity { get; set; }
    public bool IsPotion { get; set; }
    public DateTime? ReminderAt { get; set; }
}
