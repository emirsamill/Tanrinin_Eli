using System;
using System.Collections.Generic;
using TanrininEli.Core.Events;
using TanrininEli.Inventory;
using TanrininEli.Quests.Data;

namespace TanrininEli.Quests
{
    /// <summary>
    /// EventBus olaylarini dinleyerek gorev ilerlemelerini yoneten domain servisi.
    /// Dusman veya sahne siniflarina dogrudan bagimlilik tasimaz.
    /// </summary>
    public sealed class QuestService : IDisposable
    {
        private readonly IQuestLookup _questLookup;
        private readonly InventoryService _inventory;
        private readonly EventBus _eventBus;
        private readonly Dictionary<string, QuestInstance> _quests = new Dictionary<string, QuestInstance>();
        private readonly List<EventSubscription> _subscriptions = new List<EventSubscription>(5);
        private bool _disposed;

        public IReadOnlyCollection<QuestInstance> Quests => _quests.Values;

        public QuestService(IQuestLookup questLookup, InventoryService inventory = null, EventBus eventBus = null)
        {
            _questLookup = questLookup ?? throw new ArgumentNullException(nameof(questLookup));
            _inventory = inventory;
            _eventBus = eventBus ?? EventBus.Global;

            _subscriptions.Add(_eventBus.Subscribe<EnemyKilledEvent>(HandleEnemyKilled));
            _subscriptions.Add(_eventBus.Subscribe<ItemCollectedEvent>(HandleItemCollected));
            _subscriptions.Add(_eventBus.Subscribe<ItemRemovedEvent>(HandleItemRemoved));
            _subscriptions.Add(_eventBus.Subscribe<LocationReachedEvent>(HandleLocationReached));
            _subscriptions.Add(_eventBus.Subscribe<NpcTalkedEvent>(HandleNpcTalked));
        }

        public bool CanStartQuest(string questId)
        {
            if (!_questLookup.TryGetById(questId, out QuestDataSO definition))
            {
                return false;
            }

            if (_quests.TryGetValue(questId, out QuestInstance existing))
            {
                if (existing.Status == QuestStatus.Active || existing.Status == QuestStatus.ReadyToTurnIn)
                {
                    return false;
                }

                if (existing.Status == QuestStatus.Completed && !definition.IsRepeatable)
                {
                    return false;
                }
            }

            if (!string.IsNullOrEmpty(definition.PrerequisiteQuestId))
            {
                if (!_quests.TryGetValue(definition.PrerequisiteQuestId, out QuestInstance prereq) ||
                    prereq.Status != QuestStatus.Completed)
                {
                    return false;
                }
            }

            return true;
        }

        public bool StartQuest(string questId)
        {
            if (!CanStartQuest(questId) || !_questLookup.TryGetById(questId, out QuestDataSO definition))
            {
                return false;
            }

            var instance = new QuestInstance(definition, QuestStatus.Active);
            _quests[questId] = instance;

            // Baslangicta envanterde zaten bulunan CollectItem hedeflerini senkronize et.
            if (_inventory != null)
            {
                for (int i = 0; i < instance.Objectives.Count; i++)
                {
                    ObjectiveProgress obj = instance.Objectives[i];
                    if (obj.ObjectiveType == QuestObjectiveType.CollectItem)
                    {
                        obj.SetCount(_inventory.GetItemCount(obj.TargetId));
                    }
                }
            }

            _eventBus.Publish(new QuestStartedEvent(questId));
            EvaluateQuestCompletion(instance);
            return true;
        }

        public bool CompleteQuest(string questId)
        {
            if (!_quests.TryGetValue(questId, out QuestInstance instance) ||
                instance.Status != QuestStatus.ReadyToTurnIn)
            {
                return false;
            }

            if (_inventory != null)
            {
                IReadOnlyList<QuestRewardItem> rewards = instance.Definition.RewardItems;
                for (int i = 0; i < rewards.Count; i++)
                {
                    QuestRewardItem reward = rewards[i];
                    if (!string.IsNullOrEmpty(reward.ItemId) && reward.Quantity > 0)
                    {
                        _inventory.AddItem(reward.ItemId, reward.Quantity);
                    }
                }
            }

            instance.Status = QuestStatus.Completed;
            _eventBus.Publish(new QuestCompletedEvent(questId));
            return true;
        }

        public bool FailQuest(string questId)
        {
            if (!_quests.TryGetValue(questId, out QuestInstance instance))
            {
                return false;
            }

            if (instance.Status != QuestStatus.Active && instance.Status != QuestStatus.ReadyToTurnIn)
            {
                return false;
            }

            instance.Status = QuestStatus.Failed;
            _eventBus.Publish(new QuestFailedEvent(questId));
            return true;
        }

        public QuestInstance GetQuest(string questId)
        {
            return !string.IsNullOrEmpty(questId) && _quests.TryGetValue(questId, out QuestInstance instance)
                ? instance
                : null;
        }

        public QuestStatus GetQuestStatus(string questId)
        {
            return _quests.TryGetValue(questId, out QuestInstance instance)
                ? instance.Status
                : QuestStatus.NotStarted;
        }

        public void Clear()
        {
            _quests.Clear();
        }

        /// <summary>
        /// SaveSystem yuklemesi sirasinda olay yayinlamadan gorev durumunu geri yukler.
        /// </summary>
        public bool RestoreQuestState(
            string questId,
            QuestStatus status,
            string acceptedAtUtc,
            IReadOnlyDictionary<string, int> objectiveCounts)
        {
            if (!_questLookup.TryGetById(questId, out QuestDataSO definition))
            {
                return false;
            }

            var instance = new QuestInstance(definition, status, acceptedAtUtc);
            if (objectiveCounts != null)
            {
                for (int i = 0; i < instance.Objectives.Count; i++)
                {
                    ObjectiveProgress obj = instance.Objectives[i];
                    if (objectiveCounts.TryGetValue(obj.ObjectiveId, out int savedCount))
                    {
                        obj.SetCount(savedCount);
                    }
                }
            }

            _quests[questId] = instance;
            return true;
        }

        private void HandleEnemyKilled(EnemyKilledEvent evt)
        {
            AdvanceIncrementalObjectives(QuestObjectiveType.KillEnemy, evt.EnemyId, 1);
        }

        private void HandleLocationReached(LocationReachedEvent evt)
        {
            AdvanceIncrementalObjectives(QuestObjectiveType.ReachLocation, evt.ZoneId, 1);
        }

        private void HandleNpcTalked(NpcTalkedEvent evt)
        {
            AdvanceIncrementalObjectives(QuestObjectiveType.TalkToNpc, evt.NpcId, 1);
        }

        private void HandleItemCollected(ItemCollectedEvent evt)
        {
            SyncCollectObjectives(evt.ItemId, evt.TotalQuantity);
        }

        private void HandleItemRemoved(ItemRemovedEvent evt)
        {
            SyncCollectObjectives(evt.ItemId, evt.TotalQuantity);
        }

        private void AdvanceIncrementalObjectives(QuestObjectiveType type, string targetId, int delta)
        {
            if (string.IsNullOrEmpty(targetId))
            {
                return;
            }

            foreach (QuestInstance instance in _quests.Values)
            {
                if (instance.Status != QuestStatus.Active)
                {
                    continue;
                }

                bool anyChanged = false;
                for (int i = 0; i < instance.Objectives.Count; i++)
                {
                    ObjectiveProgress obj = instance.Objectives[i];
                    if (obj.ObjectiveType == type && obj.TargetId == targetId && obj.AddCount(delta))
                    {
                        anyChanged = true;
                        _eventBus.Publish(new QuestProgressUpdatedEvent(
                            instance.QuestId,
                            obj.ObjectiveId,
                            obj.CurrentCount,
                            obj.RequiredCount));
                    }
                }

                if (anyChanged)
                {
                    EvaluateQuestCompletion(instance);
                }
            }
        }

        private void SyncCollectObjectives(string itemId, int totalInventoryCount)
        {
            if (string.IsNullOrEmpty(itemId))
            {
                return;
            }

            foreach (QuestInstance instance in _quests.Values)
            {
                if (instance.Status != QuestStatus.Active && instance.Status != QuestStatus.ReadyToTurnIn)
                {
                    continue;
                }

                bool anyChanged = false;
                for (int i = 0; i < instance.Objectives.Count; i++)
                {
                    ObjectiveProgress obj = instance.Objectives[i];
                    if (obj.ObjectiveType == QuestObjectiveType.CollectItem &&
                        obj.TargetId == itemId &&
                        obj.SetCount(totalInventoryCount))
                    {
                        anyChanged = true;
                        _eventBus.Publish(new QuestProgressUpdatedEvent(
                            instance.QuestId,
                            obj.ObjectiveId,
                            obj.CurrentCount,
                            obj.RequiredCount));
                    }
                }

                if (anyChanged)
                {
                    EvaluateQuestCompletion(instance);
                }
            }
        }

        private void EvaluateQuestCompletion(QuestInstance instance)
        {
            if (instance.Status == QuestStatus.Active && instance.AreAllObjectivesCompleted)
            {
                instance.Status = QuestStatus.ReadyToTurnIn;
                _eventBus.Publish(new QuestReadyToTurnInEvent(instance.QuestId));

                if (instance.Definition.AutoCompleteOnObjectivesDone)
                {
                    CompleteQuest(instance.QuestId);
                }
            }
            else if (instance.Status == QuestStatus.ReadyToTurnIn && !instance.AreAllObjectivesCompleted)
            {
                instance.Status = QuestStatus.Active;
            }
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            for (int i = 0; i < _subscriptions.Count; i++)
            {
                _subscriptions[i].Dispose();
            }

            _subscriptions.Clear();
        }
    }
}
