using System;
using TanrininEli.Inventory.Data;
using UnityEngine;

namespace TanrininEli.Quests.Data
{
    /// <summary>
    /// ERD Varligi: QUEST_REWARD_ITEM.
    /// Gorev tamamlandiginda envantere eklenecek odul esyasini tanimlar.
    /// </summary>
    [Serializable]
    public struct QuestRewardItem
    {
        [SerializeField] private ItemDataSO item;
        [SerializeField] private string fallbackItemId;
        [SerializeField, Min(1)] private int quantity;

        public string ItemId => item != null && !string.IsNullOrEmpty(item.ItemId)
            ? item.ItemId
            : fallbackItemId;

        public int Quantity => Mathf.Max(1, quantity);

        public QuestRewardItem(string itemId, int quantity)
        {
            item = null;
            fallbackItemId = itemId;
            this.quantity = Mathf.Max(1, quantity);
        }

        public QuestRewardItem(ItemDataSO itemData, int quantity)
        {
            item = itemData;
            fallbackItemId = itemData != null ? itemData.ItemId : string.Empty;
            this.quantity = Mathf.Max(1, quantity);
        }
    }
}
