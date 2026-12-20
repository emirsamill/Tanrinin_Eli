namespace TanrininEli.Save
{
    public interface ISaveStorage
    {
        string GetSlotPath(int slotId);
        bool Exists(int slotId);
        void Write(int slotId, string serializedPayload);
        bool TryRead(int slotId, out string serializedPayload);
        bool Delete(int slotId);
    }
}
