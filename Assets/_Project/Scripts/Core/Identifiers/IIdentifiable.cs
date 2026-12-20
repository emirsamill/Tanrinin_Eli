namespace TanrininEli.Core.Identifiers
{
    /// <summary>
    /// Benzersiz kanonik kimlik (ID) tasiyan statik veri varliklari (ScriptableObject) icin ortak sozlesme.
    /// </summary>
    public interface IIdentifiable
    {
        string Id { get; }
    }
}
