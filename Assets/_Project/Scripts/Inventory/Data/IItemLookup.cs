namespace TanrininEli.Inventory.Data
{
    public interface IItemLookup
    {
        bool TryGetById(string itemId, out ItemDataSO item);
    }
}
