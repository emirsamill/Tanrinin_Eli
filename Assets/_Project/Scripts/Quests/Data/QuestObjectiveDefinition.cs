using System;
using UnityEngine;

namespace TanrininEli.Quests.Data
{
    /// <summary>
    /// ERD Varligi: QUEST_OBJECTIVE_DEF.
    /// Bir gorevin tek bir alt hedefini (KillEnemy, CollectItem, ReachLocation, TalkToNpc) tanimlar.
    /// </summary>
    [Serializable]
    public struct QuestObjectiveDefinition
    {
        [SerializeField] private string objectiveId;
        [SerializeField] private string description;
        [SerializeField] private QuestObjectiveType objectiveType;
        [SerializeField] private string targetId;
        [SerializeField, Min(1)] private int requiredCount;

        public string ObjectiveId => objectiveId;
        public string Description => description;
        public QuestObjectiveType ObjectiveType => objectiveType;
        public string TargetId => targetId;
        public int RequiredCount => Mathf.Max(1, requiredCount);

        public QuestObjectiveDefinition(
            string objectiveId,
            string description,
            QuestObjectiveType objectiveType,
            string targetId,
            int requiredCount)
        {
            this.objectiveId = objectiveId;
            this.description = description;
            this.objectiveType = objectiveType;
            this.targetId = targetId;
            this.requiredCount = Mathf.Max(1, requiredCount);
        }
    }
}
