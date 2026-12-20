using System;
using System.Collections.Generic;
using TanrininEli.Core.Identifiers;
using TanrininEli.Inventory.Data;
using UnityEngine;

namespace TanrininEli.Enemy.Data
{
    [Serializable]
    public struct LootEntry
    {
        public ItemDataSO item;
        [Range(0f, 1f)] public float dropChance;
        [Min(1)] public int minQuantity;
        [Min(1)] public int maxQuantity;
    }

    public readonly struct LootDropResult
    {
        public readonly string ItemId;
        public readonly int Quantity;

        public LootDropResult(string itemId, int quantity)
        {
            ItemId = itemId;
            Quantity = quantity;
        }
    }

    /// <summary>
    /// ERD Varligi: LOOT_TABLE & LOOT_ENTRY.
    /// Dusman oldugunde dusulecek ganimet olasiklarini tanimlar.
    /// </summary>
    [CreateAssetMenu(fileName = "SO_Loot_New", menuName = "Tanrinin Eli/Enemy/Loot Table")]
    public sealed class LootTableSO : ScriptableObject, IIdentifiable
    {
        [SerializeField] private string lootTableId = "loot_steppe_new";
        [SerializeField, Min(0)] private int guaranteedGoldMin = 5;
        [SerializeField, Min(0)] private int guaranteedGoldMax = 15;
        [SerializeField] private List<LootEntry> entries = new List<LootEntry>();

        public string Id => lootTableId;
        public string LootTableId => lootTableId;
        public int GuaranteedGoldMin => guaranteedGoldMin;
        public int GuaranteedGoldMax => guaranteedGoldMax;
        public IReadOnlyList<LootEntry> Entries => entries;

        public List<LootDropResult> RollDrops(System.Random rng = null)
        {
            var results = new List<LootDropResult>();
            for (int i = 0; i < entries.Count; i++)
            {
                LootEntry entry = entries[i];
                if (entry.item == null || string.IsNullOrEmpty(entry.item.ItemId) || entry.dropChance <= 0f)
                {
                    continue;
                }

                float roll = rng != null ? (float)rng.NextDouble() : UnityEngine.Random.value;
                if (roll <= entry.dropChance)
                {
                    int minQty = Mathf.Max(1, entry.minQuantity);
                    int maxQty = Mathf.Max(minQty, entry.maxQuantity);
                    int qty = rng != null
                        ? rng.Next(minQty, maxQty + 1)
                        : UnityEngine.Random.Range(minQty, maxQty + 1);

                    results.Add(new LootDropResult(entry.item.ItemId, qty));
                }
            }

            return results;
        }

        private void OnValidate()
        {
            if (guaranteedGoldMax < guaranteedGoldMin)
            {
                guaranteedGoldMax = guaranteedGoldMin;
            }

            if (!CanonicalIdValidator.IsValid(lootTableId, "loot_"))
            {
                Debug.LogWarning($"[LootTableSO] '{name}' gecersiz kanonik lootTableId iceriyor: '{lootTableId}' (beklenen: loot_*).", this);
            }
        }
    }
}
