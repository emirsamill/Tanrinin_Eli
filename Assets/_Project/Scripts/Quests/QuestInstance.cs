using System;
using System.Collections.Generic;
using TanrininEli.Quests.Data;

namespace TanrininEli.Quests
{
    /// <summary>
    /// ERD Varligi: QUEST_INSTANCE.
    /// Oyuncunun aldigi bir gorevin canli durumunu ve hedef ilerlemelerini tutar.
    /// </summary>
    public sealed class QuestInstance
    {
        private readonly List<ObjectiveProgress> _objectives;

        public QuestDataSO Definition { get; }
        public string QuestId => Definition.QuestId;
        public QuestStatus Status { get; internal set; }
        public string AcceptedAtUtc { get; }
        public IReadOnlyList<ObjectiveProgress> Objectives => _objectives;

        public bool AreAllObjectivesCompleted
        {
            get
            {
                for (int i = 0; i < _objectives.Count; i++)
                {
                    if (!_objectives[i].IsCompleted)
                    {
                        return false;
                    }
                }

                return true;
            }
        }

        public QuestInstance(QuestDataSO definition, QuestStatus status = QuestStatus.Active, string acceptedAtUtc = null)
        {
            Definition = definition ?? throw new ArgumentNullException(nameof(definition));
            Status = status;
            AcceptedAtUtc = string.IsNullOrEmpty(acceptedAtUtc)
                ? DateTime.UtcNow.ToString("O")
                : acceptedAtUtc;

            _objectives = new List<ObjectiveProgress>(definition.Objectives.Count);
            for (int i = 0; i < definition.Objectives.Count; i++)
            {
                _objectives.Add(new ObjectiveProgress(definition.Objectives[i]));
            }
        }
    }
}
