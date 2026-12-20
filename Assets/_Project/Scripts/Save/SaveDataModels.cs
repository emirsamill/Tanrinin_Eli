using System;
using System.Collections.Generic;

namespace TanrininEli.Save
{
    /// <summary>
    /// ERD Varligi: SAVE_PROFILE.
    /// Unity Object referansi icermez; yalnizca kanonik string ID'ler ve ilkel tipler serilestirilir.
    /// </summary>
    [Serializable]
    public sealed class SaveProfileData
    {
        public const int CurrentSchemaVersion = 1;

        public int schemaVersion = CurrentSchemaVersion;
        public int slotId;
        public string savedAtUtc;
        public string sceneName;
        public PlayerSaveData player = new PlayerSaveData();
        public InventorySaveData inventory = new InventorySaveData();
        public QuestLogSaveData quests = new QuestLogSaveData();
    }

    [Serializable]
    public sealed class PlayerSaveData
    {
        public float posX;
        public float posY;
        public float currentHp;
        public float maxHp;
        public int xp;
        public int gold;
    }

    [Serializable]
    public sealed class InventorySaveData
    {
        public int capacity;
        public List<InventorySlotSaveData> slots = new List<InventorySlotSaveData>();
    }

    [Serializable]
    public sealed class InventorySlotSaveData
    {
        public int slotIndex;
        public string itemId;
        public int quantity;
    }

    [Serializable]
    public sealed class QuestLogSaveData
    {
        public List<QuestInstanceSaveData> entries = new List<QuestInstanceSaveData>();
    }

    [Serializable]
    public sealed class QuestInstanceSaveData
    {
        public string questId;
        public int status;
        public string acceptedAtUtc;
        public List<ObjectiveProgressSaveData> objectives = new List<ObjectiveProgressSaveData>();
    }

    [Serializable]
    public sealed class ObjectiveProgressSaveData
    {
        public string objectiveId;
        public int currentCount;
    }
}
