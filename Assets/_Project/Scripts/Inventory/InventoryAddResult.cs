namespace TanrininEli.Inventory
{
    public readonly struct InventoryAddResult
    {
        public readonly int AddedQuantity;
        public readonly int RemainingQuantity;

        public bool FullyAdded => AddedQuantity > 0 && RemainingQuantity == 0;

        public InventoryAddResult(int addedQuantity, int remainingQuantity)
        {
            AddedQuantity = addedQuantity;
            RemainingQuantity = remainingQuantity;
        }
    }
}
