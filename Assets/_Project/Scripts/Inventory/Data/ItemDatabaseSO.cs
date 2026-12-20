using System.Collections.Generic;
using UnityEngine;

namespace TanrininEli.Inventory.Data
{
    /// <summary>
    /// Tum ItemDataSO varliklarini kanonik itemId uzerinden O(1) sorgulayan merkezi veritabani.
    /// </summary>
    [CreateAssetMenu(fileName = "SO_ItemDatabase", menuName = "Tanrinin Eli/Inventory/Item Database")]
    public sealed class ItemDatabaseSO : ScriptableObject, IItemLookup
    {
        [SerializeField] private List<ItemDataSO> items = new List<ItemDataSO>();

        private Dictionary<string, ItemDataSO> _lookup;

        public IReadOnlyList<ItemDataSO> Items => items;

        public bool TryGetById(string itemId, out ItemDataSO item)
        {
            if (string.IsNullOrEmpty(itemId))
            {
                item = null;
                return false;
            }

            EnsureIndex();
            return _lookup.TryGetValue(itemId, out item);
        }

        public void SetItemsForTest(IEnumerable<ItemDataSO> testItems)
        {
            items = new List<ItemDataSO>(testItems);
            RebuildIndex();
        }

        private void EnsureIndex()
        {
            if (_lookup == null)
            {
                RebuildIndex();
            }
        }

        private void RebuildIndex()
        {
            _lookup = new Dictionary<string, ItemDataSO>(items.Count);
            for (int i = 0; i < items.Count; i++)
            {
                ItemDataSO entry = items[i];
                if (entry == null || string.IsNullOrEmpty(entry.ItemId))
                {
                    continue;
                }

                if (_lookup.ContainsKey(entry.ItemId))
                {
                    Debug.LogError($"[ItemDatabaseSO] Yinelenen itemId tespit edildi: '{entry.ItemId}'.", this);
                    continue;
                }

                _lookup.Add(entry.ItemId, entry);
            }
        }

        private void OnEnable()
        {
            RebuildIndex();
        }

        private void OnValidate()
        {
            RebuildIndex();
        }
    }
}
