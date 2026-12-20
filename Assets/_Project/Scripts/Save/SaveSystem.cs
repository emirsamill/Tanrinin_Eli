using System;
using System.Collections.Generic;
using TanrininEli.Core.Events;
using TanrininEli.Inventory;
using TanrininEli.Quests;
using TanrininEli.Quests.Data;
using UnityEngine;

namespace TanrininEli.Save
{
    /// <summary>
    /// Envanter, gorev ve oyuncu durumunu surumlu JSON formatina donusturen ve geri yukleyen servis.
    /// </summary>
    public sealed class SaveSystem
    {
        private readonly ISaveStorage _storage;
        private readonly EventBus _eventBus;

        public SaveSystem(ISaveStorage storage = null, EventBus eventBus = null)
        {
            _storage = storage ?? new JsonFileSaveStorage();
            _eventBus = eventBus ?? EventBus.Global;
        }

        public SaveProfileData Save(
            int slotId,
            string sceneName,
            PlayerSaveData playerData,
            InventoryService inventory,
            QuestService quests)
        {
            var profile = new SaveProfileData
            {
                schemaVersion = SaveProfileData.CurrentSchemaVersion,
                slotId = slotId,
                savedAtUtc = DateTime.UtcNow.ToString("O"),
                sceneName = sceneName ?? string.Empty,
                player = playerData ?? new PlayerSaveData(),
                inventory = CaptureInventory(inventory),
                quests = CaptureQuests(quests)
            };

            string json = JsonUtility.ToJson(profile, prettyPrint: true);
            _storage.Write(slotId, json);
            _eventBus.Publish(new GameSavedEvent(slotId, _storage.GetSlotPath(slotId)));
            return profile;
        }

        public bool TryLoad(
            int slotId,
            InventoryService inventory,
            QuestService quests,
            out SaveProfileData profile)
        {
            profile = null;
            if (!_storage.TryRead(slotId, out string json))
            {
                return false;
            }

            try
            {
                profile = JsonUtility.FromJson<SaveProfileData>(json);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[SaveSystem] Slot {slotId} JSON parse hatasi: {ex.Message}");
                return false;
            }

            if (profile == null || profile.schemaVersion <= 0)
            {
                Debug.LogWarning($"[SaveSystem] Slot {slotId} gecersiz kayit semasi iceriyor.");
                return false;
            }

            ApplyInventory(inventory, profile.inventory);
            ApplyQuests(quests, profile.quests);

            _eventBus.Publish(new GameLoadedEvent(slotId, profile.sceneName));
            return true;
        }

        private static InventorySaveData CaptureInventory(InventoryService inventory)
        {
            var data = new InventorySaveData();
            if (inventory == null)
            {
                return data;
            }

            data.capacity = inventory.Capacity;
            for (int i = 0; i < inventory.Slots.Count; i++)
            {
                InventorySlot slot = inventory.Slots[i];
                if (slot.IsEmpty)
                {
                    continue;
                }

                data.slots.Add(new InventorySlotSaveData
                {
                    slotIndex = slot.SlotIndex,
                    itemId = slot.ItemId,
                    quantity = slot.Quantity
                });
            }

            return data;
        }

        private static QuestLogSaveData CaptureQuests(QuestService quests)
        {
            var data = new QuestLogSaveData();
            if (quests == null)
            {
                return data;
            }

            foreach (QuestInstance instance in quests.Quests)
            {
                var entry = new QuestInstanceSaveData
                {
                    questId = instance.QuestId,
                    status = (int)instance.Status,
                    acceptedAtUtc = instance.AcceptedAtUtc
                };

                for (int i = 0; i < instance.Objectives.Count; i++)
                {
                    ObjectiveProgress obj = instance.Objectives[i];
                    entry.objectives.Add(new ObjectiveProgressSaveData
                    {
                        objectiveId = obj.ObjectiveId,
                        currentCount = obj.CurrentCount
                    });
                }

                data.entries.Add(entry);
            }

            return data;
        }

        private static void ApplyInventory(InventoryService inventory, InventorySaveData savedInventory)
        {
            if (inventory == null)
            {
                return;
            }

            inventory.Clear();
            if (savedInventory == null || savedInventory.slots == null)
            {
                return;
            }

            for (int i = 0; i < savedInventory.slots.Count; i++)
            {
                InventorySlotSaveData slotData = savedInventory.slots[i];
                if (!inventory.RestoreSlot(slotData.slotIndex, slotData.itemId, slotData.quantity))
                {
                    Debug.LogWarning($"[SaveSystem] Bilinmeyen veya gecersiz envanter sloti atlandi: '{slotData.itemId}' (slot {slotData.slotIndex}).");
                }
            }
        }

        private static void ApplyQuests(QuestService quests, QuestLogSaveData savedQuests)
        {
            if (quests == null)
            {
                return;
            }

            quests.Clear();
            if (savedQuests == null || savedQuests.entries == null)
            {
                return;
            }

            for (int i = 0; i < savedQuests.entries.Count; i++)
            {
                QuestInstanceSaveData entry = savedQuests.entries[i];
                var objectiveMap = new Dictionary<string, int>(entry.objectives != null ? entry.objectives.Count : 0);
                if (entry.objectives != null)
                {
                    for (int j = 0; j < entry.objectives.Count; j++)
                    {
                        ObjectiveProgressSaveData obj = entry.objectives[j];
                        if (!string.IsNullOrEmpty(obj.objectiveId))
                        {
                            objectiveMap[obj.objectiveId] = obj.currentCount;
                        }
                    }
                }

                QuestStatus status = Enum.IsDefined(typeof(QuestStatus), entry.status)
                    ? (QuestStatus)entry.status
                    : QuestStatus.Active;

                if (!quests.RestoreQuestState(entry.questId, status, entry.acceptedAtUtc, objectiveMap))
                {
                    Debug.LogWarning($"[SaveSystem] Bilinmeyen gorev kaydi atlandi: '{entry.questId}'.");
                }
            }
        }
    }
}
