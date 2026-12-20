using System;
using System.Collections.Generic;
using TanrininEli.Core.Events;
using TanrininEli.Inventory.Data;

namespace TanrininEli.Inventory
{
    /// <summary>
    /// Yiginlanabilir (stackable), ID merkezli ve EventBus ile haberlesen envanter alan servisi.
    /// </summary>
    public sealed class InventoryService
    {
        private readonly IItemLookup _itemLookup;
        private readonly EventBus _eventBus;
        private readonly List<InventorySlot> _slots;

        public int Capacity => _slots.Count;
        public IReadOnlyList<InventorySlot> Slots => _slots;

        public InventoryService(IItemLookup itemLookup, int capacity = 24, EventBus eventBus = null)
        {
            _itemLookup = itemLookup ?? throw new ArgumentNullException(nameof(itemLookup));
            _eventBus = eventBus ?? EventBus.Global;

            int safeCapacity = Math.Max(1, capacity);
            _slots = new List<InventorySlot>(safeCapacity);
            for (int i = 0; i < safeCapacity; i++)
            {
                _slots.Add(new InventorySlot(i));
            }
        }

        public InventoryAddResult AddItem(string itemId, int quantity)
        {
            if (quantity <= 0 || !_itemLookup.TryGetById(itemId, out ItemDataSO definition))
            {
                return new InventoryAddResult(0, Math.Max(0, quantity));
            }

            int remaining = quantity;
            int maxStack = Math.Max(1, definition.MaxStack);

            // 1. Once ayni itemId'ye sahip dolu olmayan slotlari doldur.
            for (int i = 0; i < _slots.Count && remaining > 0; i++)
            {
                InventorySlot slot = _slots[i];
                if (!slot.IsEmpty && slot.ItemId == itemId && slot.Quantity < maxStack)
                {
                    int space = maxStack - slot.Quantity;
                    int toAdd = Math.Min(space, remaining);
                    slot.AddQuantity(toAdd);
                    remaining -= toAdd;
                }
            }

            // 2. Kalan miktari bos slotlara yerlestir.
            for (int i = 0; i < _slots.Count && remaining > 0; i++)
            {
                InventorySlot slot = _slots[i];
                if (slot.IsEmpty)
                {
                    int toAdd = Math.Min(maxStack, remaining);
                    slot.Set(itemId, toAdd);
                    remaining -= toAdd;
                }
            }

            int added = quantity - remaining;
            if (added > 0)
            {
                int total = GetItemCount(itemId);
                _eventBus.Publish(new ItemCollectedEvent(itemId, added, total));
            }

            return new InventoryAddResult(added, remaining);
        }

        public bool RemoveItem(string itemId, int quantity, bool allowQuestItem = false)
        {
            if (quantity <= 0 || !_itemLookup.TryGetById(itemId, out ItemDataSO definition))
            {
                return false;
            }

            if (definition.IsQuestItem && !allowQuestItem)
            {
                return false;
            }

            if (GetItemCount(itemId) < quantity)
            {
                return false;
            }

            int remaining = quantity;
            for (int i = _slots.Count - 1; i >= 0 && remaining > 0; i--)
            {
                InventorySlot slot = _slots[i];
                if (!slot.IsEmpty && slot.ItemId == itemId)
                {
                    int toRemove = Math.Min(slot.Quantity, remaining);
                    slot.AddQuantity(-toRemove);
                    remaining -= toRemove;
                }
            }

            int total = GetItemCount(itemId);
            _eventBus.Publish(new ItemRemovedEvent(itemId, quantity, total));
            return true;
        }

        public int GetItemCount(string itemId)
        {
            if (string.IsNullOrEmpty(itemId))
            {
                return 0;
            }

            int total = 0;
            for (int i = 0; i < _slots.Count; i++)
            {
                InventorySlot slot = _slots[i];
                if (!slot.IsEmpty && slot.ItemId == itemId)
                {
                    total += slot.Quantity;
                }
            }

            return total;
        }

        public bool HasItem(string itemId, int quantity = 1)
        {
            return quantity > 0 && GetItemCount(itemId) >= quantity;
        }

        public void Clear()
        {
            for (int i = 0; i < _slots.Count; i++)
            {
                _slots[i].Clear();
            }
        }

        /// <summary>
        /// SaveSystem yuklemesi sirasinda olay yayinlamadan slot durumunu geri yukler.
        /// </summary>
        public bool RestoreSlot(int slotIndex, string itemId, int quantity)
        {
            if (slotIndex < 0 || slotIndex >= _slots.Count || quantity <= 0)
            {
                return false;
            }

            if (!_itemLookup.TryGetById(itemId, out ItemDataSO definition))
            {
                return false;
            }

            int clampedQuantity = Math.Min(quantity, Math.Max(1, definition.MaxStack));
            _slots[slotIndex].Set(itemId, clampedQuantity);
            return true;
        }
    }
}
