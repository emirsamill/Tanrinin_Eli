using TanrininEli.Core.Identifiers;
using UnityEngine;

namespace TanrininEli.Inventory.Data
{
    /// <summary>
    /// ERD Varligi: ITEM_DEFINITION.
    /// Calisma zamaninda degistirilmeyen statik esya tanimi.
    /// </summary>
    [CreateAssetMenu(fileName = "SO_Item_New", menuName = "Tanrinin Eli/Inventory/Item Data")]
    public sealed class ItemDataSO : ScriptableObject, IIdentifiable
    {
        [Header("Kimlik (PK)")]
        [SerializeField] private string itemId = "item_mat_new";
        [SerializeField] private string displayName = "Yeni Esya";
        [SerializeField, TextArea(2, 4)] private string description;

        [Header("Siniflandirma")]
        [SerializeField] private ItemType itemType = ItemType.Material;
        [SerializeField] private ItemRarity rarity = ItemRarity.Common;
        [SerializeField] private Sprite icon;

        [Header("Envanter ve Ekonomi")]
        [SerializeField, Min(1)] private int maxStack = 20;
        [SerializeField] private bool isQuestItem;
        [SerializeField, Min(0)] private int baseValue = 10;

        public string Id => itemId;
        public string ItemId => itemId;
        public string DisplayName => displayName;
        public string Description => description;
        public ItemType ItemType => itemType;
        public ItemRarity Rarity => rarity;
        public Sprite Icon => icon;
        public int MaxStack => maxStack;
        public bool IsQuestItem => isQuestItem || itemType == ItemType.QuestItem;
        public int BaseValue => baseValue;

        /// <summary>
        /// Birim testleri ve programatik olusturma icin veri yapilandirma yardimcisi.
        /// </summary>
        public void ConfigureForTest(
            string id,
            string name,
            ItemType type,
            int stackLimit = 20,
            bool questItem = false,
            ItemRarity itemRarity = ItemRarity.Common,
            int value = 10)
        {
            itemId = id;
            displayName = name;
            itemType = type;
            maxStack = Mathf.Max(1, stackLimit);
            isQuestItem = questItem || type == ItemType.QuestItem;
            rarity = itemRarity;
            baseValue = Mathf.Max(0, value);
        }

        private void OnValidate()
        {
            maxStack = Mathf.Max(1, maxStack);
            baseValue = Mathf.Max(0, baseValue);
            if (itemType == ItemType.QuestItem)
            {
                isQuestItem = true;
            }

            if (!CanonicalIdValidator.IsValid(itemId, "item_"))
            {
                Debug.LogWarning($"[ItemDataSO] '{name}' gecersiz kanonik itemId iceriyor: '{itemId}' (beklenen: item_*).", this);
            }
        }
    }
}
