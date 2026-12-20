namespace TanrininEli.Inventory
{
    /// <summary>
    /// ERD Varligi: INVENTORY_SLOT.
    /// Calisma zamanindaki tek bir envanter hucresini temsil eder.
    /// </summary>
    public sealed class InventorySlot
    {
        public int SlotIndex { get; }
        public string ItemId { get; private set; }
        public int Quantity { get; private set; }
        public bool IsEmpty => string.IsNullOrEmpty(ItemId) || Quantity <= 0;

        public InventorySlot(int slotIndex)
        {
            SlotIndex = slotIndex;
            Clear();
        }

        public void Set(string itemId, int quantity)
        {
            if (string.IsNullOrEmpty(itemId) || quantity <= 0)
            {
                Clear();
                return;
            }

            ItemId = itemId;
            Quantity = quantity;
        }

        public void AddQuantity(int delta)
        {
            Quantity += delta;
            if (Quantity <= 0)
            {
                Clear();
            }
        }

        public void Clear()
        {
            ItemId = string.Empty;
            Quantity = 0;
        }
    }
}
