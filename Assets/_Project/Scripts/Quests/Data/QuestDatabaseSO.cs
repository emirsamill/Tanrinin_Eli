using System.Collections.Generic;
using UnityEngine;

namespace TanrininEli.Quests.Data
{
    /// <summary>
    /// Tum QuestDataSO varliklarini kanonik questId uzerinden O(1) sorgulayan veritabani.
    /// </summary>
    [CreateAssetMenu(fileName = "SO_QuestDatabase", menuName = "Tanrinin Eli/Quests/Quest Database")]
    public sealed class QuestDatabaseSO : ScriptableObject, IQuestLookup
    {
        [SerializeField] private List<QuestDataSO> quests = new List<QuestDataSO>();

        private Dictionary<string, QuestDataSO> _lookup;

        public IReadOnlyList<QuestDataSO> Quests => quests;

        public bool TryGetById(string questId, out QuestDataSO quest)
        {
            if (string.IsNullOrEmpty(questId))
            {
                quest = null;
                return false;
            }

            EnsureIndex();
            return _lookup.TryGetValue(questId, out quest);
        }

        public void SetQuestsForTest(IEnumerable<QuestDataSO> testQuests)
        {
            quests = new List<QuestDataSO>(testQuests);
            RebuildIndex();
        }

        private void EnsureIndex()
        {
            if (_lookup == null)
            {
                RebuildIndex();
            }
        }

        private void RebuildIndex()
        {
            _lookup = new Dictionary<string, QuestDataSO>(quests.Count);
            for (int i = 0; i < quests.Count; i++)
            {
                QuestDataSO entry = quests[i];
                if (entry == null || string.IsNullOrEmpty(entry.QuestId))
                {
                    continue;
                }

                if (_lookup.ContainsKey(entry.QuestId))
                {
                    Debug.LogError($"[QuestDatabaseSO] Yinelenen questId tespit edildi: '{entry.QuestId}'.", this);
                    continue;
                }

                _lookup.Add(entry.QuestId, entry);
            }
        }

        private void OnEnable()
        {
            RebuildIndex();
        }

        private void OnValidate()
        {
            RebuildIndex();
        }
    }
}
