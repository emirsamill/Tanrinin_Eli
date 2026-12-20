using System;
using System.IO;
using System.Text;
using UnityEngine;

namespace TanrininEli.Save
{
    /// <summary>
    /// Atomik yazma (.tmp -> .bak yedekleme -> hedef degistirme) destekli JSON dosya depolama katmani.
    /// </summary>
    public sealed class JsonFileSaveStorage : ISaveStorage
    {
        private readonly string _directoryPath;

        public JsonFileSaveStorage(string customDirectoryPath = null)
        {
            _directoryPath = string.IsNullOrWhiteSpace(customDirectoryPath)
                ? Path.Combine(Application.persistentDataPath, "Saves")
                : customDirectoryPath;
        }

        public string GetSlotPath(int slotId)
        {
            if (slotId < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(slotId), "Kayit slot numarasi negatif olamaz.");
            }

            return Path.Combine(_directoryPath, $"slot_{slotId}.json");
        }

        public bool Exists(int slotId)
        {
            return File.Exists(GetSlotPath(slotId));
        }

        public void Write(int slotId, string serializedPayload)
        {
            if (!Directory.Exists(_directoryPath))
            {
                Directory.CreateDirectory(_directoryPath);
            }

            string targetPath = GetSlotPath(slotId);
            string tempPath = targetPath + ".tmp";
            string backupPath = targetPath + ".bak";

            File.WriteAllText(tempPath, serializedPayload, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));

            if (File.Exists(targetPath))
            {
                File.Replace(tempPath, targetPath, backupPath);
            }
            else
            {
                File.Move(tempPath, targetPath);
            }
        }

        public bool TryRead(int slotId, out string serializedPayload)
        {
            string targetPath = GetSlotPath(slotId);
            if (!File.Exists(targetPath))
            {
                serializedPayload = null;
                return false;
            }

            serializedPayload = File.ReadAllText(targetPath, Encoding.UTF8);
            return !string.IsNullOrWhiteSpace(serializedPayload);
        }

        public bool Delete(int slotId)
        {
            string targetPath = GetSlotPath(slotId);
            if (!File.Exists(targetPath))
            {
                return false;
            }

            File.Delete(targetPath);
            return true;
        }
    }
}
