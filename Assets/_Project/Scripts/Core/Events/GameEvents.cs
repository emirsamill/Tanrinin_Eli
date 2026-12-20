using UnityEngine;

namespace TanrininEli.Core.Events
{
    public readonly struct PlayerDamagedEvent : IGameEvent
    {
        public readonly float DamageAmount;
        public readonly float CurrentHealth;
        public readonly float MaxHealth;

        public PlayerDamagedEvent(float damageAmount, float currentHealth, float maxHealth)
        {
            DamageAmount = damageAmount;
            CurrentHealth = currentHealth;
            MaxHealth = maxHealth;
        }
    }

    public readonly struct PlayerDiedEvent : IGameEvent
    {
        public readonly Vector2 DeathPosition;

        public PlayerDiedEvent(Vector2 deathPosition)
        {
            DeathPosition = deathPosition;
        }
    }

    public readonly struct EnemyStateChangedEvent : IGameEvent
    {
        public readonly EntityId EntityId;
        public readonly string EnemyId;
        public readonly string PreviousState;
        public readonly string CurrentState;

        public EnemyStateChangedEvent(EntityId entityId, string enemyId, string previousState, string currentState)
        {
            EntityId = entityId;
            EnemyId = enemyId;
            PreviousState = previousState;
            CurrentState = currentState;
        }
    }

    public readonly struct EnemyKilledEvent : IGameEvent
    {
        public readonly EntityId EntityId;
        public readonly string EnemyId;
        public readonly Vector2 DeathPosition;

        public EnemyKilledEvent(EntityId entityId, string enemyId, Vector2 deathPosition)
        {
            EntityId = entityId;
            EnemyId = enemyId;
            DeathPosition = deathPosition;
        }
    }

    public readonly struct ItemCollectedEvent : IGameEvent
    {
        public readonly string ItemId;
        public readonly int DeltaQuantity;
        public readonly int TotalQuantity;

        public ItemCollectedEvent(string itemId, int deltaQuantity, int totalQuantity)
        {
            ItemId = itemId;
            DeltaQuantity = deltaQuantity;
            TotalQuantity = totalQuantity;
        }
    }

    public readonly struct ItemRemovedEvent : IGameEvent
    {
        public readonly string ItemId;
        public readonly int DeltaQuantity;
        public readonly int TotalQuantity;

        public ItemRemovedEvent(string itemId, int deltaQuantity, int totalQuantity)
        {
            ItemId = itemId;
            DeltaQuantity = deltaQuantity;
            TotalQuantity = totalQuantity;
        }
    }

    public readonly struct LocationReachedEvent : IGameEvent
    {
        public readonly string ZoneId;

        public LocationReachedEvent(string zoneId)
        {
            ZoneId = zoneId;
        }
    }

    public readonly struct NpcTalkedEvent : IGameEvent
    {
        public readonly string NpcId;

        public NpcTalkedEvent(string npcId)
        {
            NpcId = npcId;
        }
    }

    public readonly struct QuestStartedEvent : IGameEvent
    {
        public readonly string QuestId;

        public QuestStartedEvent(string questId)
        {
            QuestId = questId;
        }
    }

    public readonly struct QuestProgressUpdatedEvent : IGameEvent
    {
        public readonly string QuestId;
        public readonly string ObjectiveId;
        public readonly int CurrentCount;
        public readonly int RequiredCount;

        public QuestProgressUpdatedEvent(string questId, string objectiveId, int currentCount, int requiredCount)
        {
            QuestId = questId;
            ObjectiveId = objectiveId;
            CurrentCount = currentCount;
            RequiredCount = requiredCount;
        }
    }

    public readonly struct QuestReadyToTurnInEvent : IGameEvent
    {
        public readonly string QuestId;

        public QuestReadyToTurnInEvent(string questId)
        {
            QuestId = questId;
        }
    }

    public readonly struct QuestCompletedEvent : IGameEvent
    {
        public readonly string QuestId;

        public QuestCompletedEvent(string questId)
        {
            QuestId = questId;
        }
    }

    public readonly struct QuestFailedEvent : IGameEvent
    {
        public readonly string QuestId;

        public QuestFailedEvent(string questId)
        {
            QuestId = questId;
        }
    }

    public readonly struct GameSavedEvent : IGameEvent
    {
        public readonly int SlotId;
        public readonly string FilePath;

        public GameSavedEvent(int slotId, string filePath)
        {
            SlotId = slotId;
            FilePath = filePath;
        }
    }

    public readonly struct GameLoadedEvent : IGameEvent
    {
        public readonly int SlotId;
        public readonly string SceneName;

        public GameLoadedEvent(int slotId, string sceneName)
        {
            SlotId = slotId;
            SceneName = sceneName;
        }
    }
}
