using System.Collections.Generic;
using TanrininEli.Core.Identifiers;
using UnityEngine;

namespace TanrininEli.Quests.Data
{
    /// <summary>
    /// ERD Varligi: QUEST_DEFINITION.
    /// Calisma zamaninda degistirilmeyen statik gorev tanimi.
    /// </summary>
    [CreateAssetMenu(fileName = "SO_Quest_New", menuName = "Tanrinin Eli/Quests/Quest Data")]
    public sealed class QuestDataSO : ScriptableObject, IIdentifiable
    {
        [Header("Kimlik (PK)")]
        [SerializeField] private string questId = "quest_ch1_new";
        [SerializeField] private string title = "Yeni Gorev";
        [SerializeField, TextArea(2, 5)] private string description;
        [SerializeField] private string giverNpcId = "npc_camp_elder";

        [Header("Kurallar ve On Kosul (FK)")]
        [SerializeField] private string prerequisiteQuestId;
        [SerializeField] private bool isRepeatable;
        [SerializeField] private bool autoCompleteOnObjectivesDone;

        [Header("Hedefler (QUEST_OBJECTIVE_DEF)")]
        [SerializeField] private List<QuestObjectiveDefinition> objectives = new List<QuestObjectiveDefinition>();

        [Header("Oduller (QUEST_REWARD_ITEM)")]
        [SerializeField, Min(0)] private int rewardXp = 100;
        [SerializeField, Min(0)] private int rewardGold = 40;
        [SerializeField] private List<QuestRewardItem> rewardItems = new List<QuestRewardItem>();

        public string Id => questId;
        public string QuestId => questId;
        public string Title => title;
        public string Description => description;
        public string GiverNpcId => giverNpcId;
        public string PrerequisiteQuestId => prerequisiteQuestId;
        public bool IsRepeatable => isRepeatable;
        public bool AutoCompleteOnObjectivesDone => autoCompleteOnObjectivesDone;
        public IReadOnlyList<QuestObjectiveDefinition> Objectives => objectives;
        public int RewardXp => rewardXp;
        public int RewardGold => rewardGold;
        public IReadOnlyList<QuestRewardItem> RewardItems => rewardItems;

        public void ConfigureForTest(
            string id,
            string questTitle,
            IEnumerable<QuestObjectiveDefinition> objectiveDefs,
            IEnumerable<QuestRewardItem> rewards = null,
            string prerequisiteId = null,
            bool repeatable = false,
            bool autoComplete = false,
            int xp = 100,
            int gold = 40)
        {
            questId = id;
            title = questTitle;
            prerequisiteQuestId = prerequisiteId ?? string.Empty;
            isRepeatable = repeatable;
            autoCompleteOnObjectivesDone = autoComplete;
            rewardXp = Mathf.Max(0, xp);
            rewardGold = Mathf.Max(0, gold);
            objectives = new List<QuestObjectiveDefinition>(objectiveDefs);
            rewardItems = rewards != null ? new List<QuestRewardItem>(rewards) : new List<QuestRewardItem>();
        }

        private void OnValidate()
        {
            rewardXp = Mathf.Max(0, rewardXp);
            rewardGold = Mathf.Max(0, rewardGold);

            if (!CanonicalIdValidator.IsValid(questId, "quest_"))
            {
                Debug.LogWarning($"[QuestDataSO] '{name}' gecersiz kanonik questId iceriyor: '{questId}' (beklenen: quest_*).", this);
            }
        }
    }
}
