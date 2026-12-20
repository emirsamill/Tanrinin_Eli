using NUnit.Framework;
using TanrininEli.Core.Events;
using TanrininEli.Inventory;
using TanrininEli.Inventory.Data;
using UnityEngine;

namespace TanrininEli.Tests.EditMode
{
    public sealed class InventoryServiceTests
    {
        private ItemDataSO _wolfPelt;
        private ItemDataSO _tengriSeal;
        private ItemDatabaseSO _database;
        private EventBus _bus;

        [SetUp]
        public void SetUp()
        {
            _bus = new EventBus();

            _wolfPelt = ScriptableObject.CreateInstance<ItemDataSO>();
            _wolfPelt.ConfigureForTest("item_mat_wolf_pelt", "Bozkir Kurdu Postu", ItemType.Material, stackLimit: 5);

            _tengriSeal = ScriptableObject.CreateInstance<ItemDataSO>();
            _tengriSeal.ConfigureForTest("item_quest_tengri_seal", "Kirik Tengri Muhru", ItemType.QuestItem, stackLimit: 1, questItem: true);

            _database = ScriptableObject.CreateInstance<ItemDatabaseSO>();
            _database.SetItemsForTest(new[] { _wolfPelt, _tengriSeal });
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_database);
            Object.DestroyImmediate(_tengriSeal);
            Object.DestroyImmediate(_wolfPelt);
        }

        [Test]
        public void AddItem_StacksUpToMaxStack_AndReturnsOverflowWhenFull()
        {
            var inventory = new InventoryService(_database, capacity: 2, eventBus: _bus);
            int collectedEvents = 0;
            _bus.Subscribe<ItemCollectedEvent>(_ => collectedEvents++);

            InventoryAddResult first = inventory.AddItem("item_mat_wolf_pelt", 7);
            Assert.AreEqual(7, first.AddedQuantity);
            Assert.AreEqual(0, first.RemainingQuantity);
            Assert.AreEqual(5, inventory.Slots[0].Quantity);
            Assert.AreEqual(2, inventory.Slots[1].Quantity);

            InventoryAddResult second = inventory.AddItem("item_mat_wolf_pelt", 5);
            Assert.AreEqual(3, second.AddedQuantity);
            Assert.AreEqual(2, second.RemainingQuantity);
            Assert.AreEqual(10, inventory.GetItemCount("item_mat_wolf_pelt"));
            Assert.AreEqual(2, collectedEvents);
        }

        [Test]
        public void RemoveItem_ProtectsQuestItemsUnlessExplicitlyAllowed()
        {
            var inventory = new InventoryService(_database, capacity: 4, eventBus: _bus);
            inventory.AddItem("item_quest_tengri_seal", 1);

            Assert.IsFalse(inventory.RemoveItem("item_quest_tengri_seal", 1, allowQuestItem: false));
            Assert.AreEqual(1, inventory.GetItemCount("item_quest_tengri_seal"));

            Assert.IsTrue(inventory.RemoveItem("item_quest_tengri_seal", 1, allowQuestItem: true));
            Assert.AreEqual(0, inventory.GetItemCount("item_quest_tengri_seal"));
        }
    }
}
