using NUnit.Framework;
using TanrininEli.Core.Events;
using TanrininEli.Inventory;
using TanrininEli.Inventory.Data;
using TanrininEli.Quests;
using TanrininEli.Quests.Data;
using UnityEngine;

namespace TanrininEli.Tests.EditMode
{
    public sealed class QuestServiceTests
    {
        private EventBus _bus;
        private ItemDataSO _wolfPelt;
        private ItemDataSO _kumisFlask;
        private ItemDatabaseSO _itemDb;
        private QuestDataSO _questWolves;
        private QuestDataSO _questSeal;
        private QuestDatabaseSO _questDb;
        private InventoryService _inventory;
        private QuestService _quests;

        [SetUp]
        public void SetUp()
        {
            _bus = new EventBus();

            _wolfPelt = ScriptableObject.CreateInstance<ItemDataSO>();
            _wolfPelt.ConfigureForTest("item_mat_wolf_pelt", "Bozkir Kurdu Postu", ItemType.Material, stackLimit: 20);

            _kumisFlask = ScriptableObject.CreateInstance<ItemDataSO>();
            _kumisFlask.ConfigureForTest("item_cons_kumis_flask", "Kimiz Matarasi", ItemType.Consumable, stackLimit: 5);

            _itemDb = ScriptableObject.CreateInstance<ItemDatabaseSO>();
            _itemDb.SetItemsForTest(new[] { _wolfPelt, _kumisFlask });

            _questWolves = ScriptableObject.CreateInstance<QuestDataSO>();
            _questWolves.ConfigureForTest(
                id: "quest_ch1_clear_wolves",
                questTitle: "Oba Sinirindaki Kurtlar",
                objectiveDefs: new[]
                {
                    new QuestObjectiveDefinition("obj_clear_wolves_01", "3 kurt oldur", QuestObjectiveType.KillEnemy, "enemy_steppe_wolf", 3),
                    new QuestObjectiveDefinition("obj_clear_wolves_02", "2 post topla", QuestObjectiveType.CollectItem, "item_mat_wolf_pelt", 2)
                },
                rewards: new[] { new QuestRewardItem("item_cons_kumis_flask", 2) });

            _questSeal = ScriptableObject.CreateInstance<QuestDataSO>();
            _questSeal.ConfigureForTest(
                id: "quest_ch1_reclaim_seal",
                questTitle: "Tanrinin Muhrunu Geri Al",
                objectiveDefs: new[]
                {
                    new QuestObjectiveDefinition("obj_reclaim_seal_01", "Sunaga ulas", QuestObjectiveType.ReachLocation, "zone_ch1_ancient_altar", 1)
                },
                prerequisiteId: "quest_ch1_clear_wolves");

            _questDb = ScriptableObject.CreateInstance<QuestDatabaseSO>();
            _questDb.SetQuestsForTest(new[] { _questWolves, _questSeal });

            _inventory = new InventoryService(_itemDb, capacity: 12, eventBus: _bus);
            _quests = new QuestService(_questDb, _inventory, _bus);
        }

        [TearDown]
        public void TearDown()
        {
            _quests.Dispose();
            Object.DestroyImmediate(_questDb);
            Object.DestroyImmediate(_questSeal);
            Object.DestroyImmediate(_questWolves);
            Object.DestroyImmediate(_itemDb);
            Object.DestroyImmediate(_kumisFlask);
            Object.DestroyImmediate(_wolfPelt);
        }

        [Test]
        public void QuestLifecycle_ProgressesViaEvents_GrantsRewards_AndUnlocksPrerequisite()
        {
            Assert.IsFalse(_quests.CanStartQuest("quest_ch1_reclaim_seal"));
            Assert.IsTrue(_quests.StartQuest("quest_ch1_clear_wolves"));

            _bus.Publish(new EnemyKilledEvent(EntityId.FromULong(1), "enemy_steppe_wolf", Vector2.zero));
            _bus.Publish(new EnemyKilledEvent(EntityId.FromULong(2), "enemy_steppe_wolf", Vector2.zero));
            _bus.Publish(new EnemyKilledEvent(EntityId.FromULong(3), "enemy_steppe_wolf", Vector2.zero));
            Assert.AreEqual(QuestStatus.Active, _quests.GetQuestStatus("quest_ch1_clear_wolves"));

            _inventory.AddItem("item_mat_wolf_pelt", 2);
            Assert.AreEqual(QuestStatus.ReadyToTurnIn, _quests.GetQuestStatus("quest_ch1_clear_wolves"));

            // Removing required collect item rolls status back from ReadyToTurnIn to Active
            _inventory.RemoveItem("item_mat_wolf_pelt", 1);
            Assert.AreEqual(QuestStatus.Active, _quests.GetQuestStatus("quest_ch1_clear_wolves"));

            _inventory.AddItem("item_mat_wolf_pelt", 1);
            Assert.AreEqual(QuestStatus.ReadyToTurnIn, _quests.GetQuestStatus("quest_ch1_clear_wolves"));

            Assert.IsTrue(_quests.CompleteQuest("quest_ch1_clear_wolves"));
            Assert.AreEqual(QuestStatus.Completed, _quests.GetQuestStatus("quest_ch1_clear_wolves"));
            Assert.AreEqual(2, _inventory.GetItemCount("item_cons_kumis_flask"));

            // Prerequisite quest is now unlocked
            Assert.IsTrue(_quests.CanStartQuest("quest_ch1_reclaim_seal"));
            Assert.IsTrue(_quests.StartQuest("quest_ch1_reclaim_seal"));
            _bus.Publish(new LocationReachedEvent("zone_ch1_ancient_altar"));
            Assert.AreEqual(QuestStatus.ReadyToTurnIn, _quests.GetQuestStatus("quest_ch1_reclaim_seal"));
        }
    }
}
