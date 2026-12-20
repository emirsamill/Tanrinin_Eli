namespace TanrininEli.Quests.Data
{
    public interface IQuestLookup
    {
        bool TryGetById(string questId, out QuestDataSO quest);
    }
}
