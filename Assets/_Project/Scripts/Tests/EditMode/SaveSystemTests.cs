using System;
using System.IO;
using NUnit.Framework;
using TanrininEli.Core.Events;
using TanrininEli.Inventory;
using TanrininEli.Inventory.Data;
using TanrininEli.Quests;
using TanrininEli.Quests.Data;
using TanrininEli.Save;
using UnityEngine;

namespace TanrininEli.Tests.EditMode
{
    public sealed class SaveSystemTests
    {
        private string _tempDir;
        private EventBus _bus;
        private ItemDataSO _wolfPelt;
        private ItemDatabaseSO _itemDb;
        private QuestDataSO _questWolves;
        private QuestDatabaseSO _questDb;

        [SetUp]
        public void SetUp()
        {
            _tempDir = Path.Combine(Path.GetTempPath(), "TanrininEli_SaveTests_" + Guid.NewGuid().ToString("N"));
            _bus = new EventBus();

            _wolfPelt = ScriptableObject.CreateInstance<ItemDataSO>();
            _wolfPelt.ConfigureForTest("item_mat_wolf_pelt", "Bozkir Kurdu Postu", ItemType.Material, stackLimit: 20);

            _itemDb = ScriptableObject.CreateInstance<ItemDatabaseSO>();
            _itemDb.SetItemsForTest(new[] { _wolfPelt });

            _questWolves = ScriptableObject.CreateInstance<QuestDataSO>();
            _questWolves.ConfigureForTest(
                id: "quest_ch1_clear_wolves",
                questTitle: "Oba Sinirindaki Kurtlar",
                objectiveDefs: new[]
                {
                    new QuestObjectiveDefinition("obj_clear_wolves_01", "3 kurt oldur", QuestObjectiveType.KillEnemy, "enemy_steppe_wolf", 3)
                });

            _questDb = ScriptableObject.CreateInstance<QuestDatabaseSO>();
            _questDb.SetQuestsForTest(new[] { _questWolves });
        }

        [TearDown]
        public void TearDown()
        {
            UnityEngine.Object.DestroyImmediate(_questDb);
            UnityEngine.Object.DestroyImmediate(_questWolves);
            UnityEngine.Object.DestroyImmediate(_itemDb);
            UnityEngine.Object.DestroyImmediate(_wolfPelt);

            if (Directory.Exists(_tempDir))
            {
                Directory.Delete(_tempDir, recursive: true);
            }
        }

        [Test]
        public void SaveAndLoad_RoundTripsPlayerInventoryAndQuestsAtomically()
        {
            var storage = new JsonFileSaveStorage(_tempDir);
            var saveSystem = new SaveSystem(storage, _bus);

            var invA = new InventoryService(_itemDb, capacity: 8, eventBus: _bus);
            using var questsA = new QuestService(_questDb, invA, _bus);

            invA.AddItem("item_mat_wolf_pelt", 4);
            questsA.StartQuest("quest_ch1_clear_wolves");
            _bus.Publish(new EnemyKilledEvent(EntityId.FromULong(1), "enemy_steppe_wolf", Vector2.zero));
            _bus.Publish(new EnemyKilledEvent(EntityId.FromULong(2), "enemy_steppe_wolf", Vector2.zero));

            var playerData = new PlayerSaveData
            {
                posX = 12.5f,
                posY = -3.25f,
                currentHp = 72f,
                maxHp = 100f,
                xp = 140,
                gold = 55
            };

            saveSystem.Save(1, "SCN_Lvl01_SteppeOutpost", playerData, invA, questsA);
            Assert.IsTrue(storage.Exists(1));

            // Second save tests atomic File.Replace backup behavior (.bak creation)
            saveSystem.Save(1, "SCN_Lvl01_SteppeOutpost", playerData, invA, questsA);
            Assert.IsTrue(File.Exists(storage.GetSlotPath(1) + ".bak"));

            // Restore into fresh services
            var busB = new EventBus();
            var invB = new InventoryService(_itemDb, capacity: 8, eventBus: busB);
            using var questsB = new QuestService(_questDb, invB, busB);

            bool loaded = saveSystem.TryLoad(1, invB, questsB, out SaveProfileData loadedProfile);

            Assert.IsTrue(loaded);
            Assert.AreEqual(SaveProfileData.CurrentSchemaVersion, loadedProfile.schemaVersion);
            Assert.AreEqual("SCN_Lvl01_SteppeOutpost", loadedProfile.sceneName);
            Assert.AreEqual(12.5f, loadedProfile.player.posX, 0.001f);
            Assert.AreEqual(72f, loadedProfile.player.currentHp, 0.001f);
            Assert.AreEqual(4, invB.GetItemCount("item_mat_wolf_pelt"));

            QuestInstance restoredQuest = questsB.GetQuest("quest_ch1_clear_wolves");
            Assert.IsNotNull(restoredQuest);
            Assert.AreEqual(QuestStatus.Active, restoredQuest.Status);
            Assert.AreEqual(2, restoredQuest.Objectives[0].CurrentCount);
        }
    }
}
