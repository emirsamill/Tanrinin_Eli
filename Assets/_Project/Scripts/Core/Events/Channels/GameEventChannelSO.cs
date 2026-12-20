using System;
using UnityEngine;

namespace TanrininEli.Core.Events.Channels
{
    /// <summary>
    /// Tip-parametreli ScriptableObject olay kanallari icin temel sinif.
    /// </summary>
    public abstract class GameEventChannelSO<T> : ScriptableObject
    {
        public event Action<T> Raised;

        public void Raise(T value)
        {
            Raised?.Invoke(value);
        }

        public void ClearListeners()
        {
            Raised = null;
        }
    }
}
