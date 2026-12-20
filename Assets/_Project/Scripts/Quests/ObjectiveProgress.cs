using System;
using TanrininEli.Quests.Data;

namespace TanrininEli.Quests
{
    /// <summary>
    /// ERD Varligi: OBJECTIVE_PROGRESS.
    /// Tek bir gorev hedefinin calisma zamanindaki ilerleme sayacini tutar.
    /// </summary>
    public sealed class ObjectiveProgress
    {
        public QuestObjectiveDefinition Definition { get; }
        public string ObjectiveId => Definition.ObjectiveId;
        public QuestObjectiveType ObjectiveType => Definition.ObjectiveType;
        public string TargetId => Definition.TargetId;
        public int RequiredCount => Definition.RequiredCount;
        public int CurrentCount { get; private set; }
        public bool IsCompleted => CurrentCount >= RequiredCount;

        public ObjectiveProgress(QuestObjectiveDefinition definition, int initialCount = 0)
        {
            Definition = definition;
            CurrentCount = Math.Clamp(initialCount, 0, definition.RequiredCount);
        }

        public bool AddCount(int delta)
        {
            if (delta <= 0 || IsCompleted)
            {
                return false;
            }

            int next = Math.Min(RequiredCount, CurrentCount + delta);
            if (next == CurrentCount)
            {
                return false;
            }

            CurrentCount = next;
            return true;
        }

        public bool SetCount(int absoluteCount)
        {
            int clamped = Math.Clamp(absoluteCount, 0, RequiredCount);
            if (clamped == CurrentCount)
            {
                return false;
            }

            CurrentCount = clamped;
            return true;
        }
    }
}
