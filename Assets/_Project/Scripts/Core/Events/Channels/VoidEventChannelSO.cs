using System;
using UnityEngine;

namespace TanrininEli.Core.Events.Channels
{
    /// <summary>
    /// Tasarimci ve UI/SFX/VFX baglantilari icin parametresiz ScriptableObject olay kanali.
    /// </summary>
    [CreateAssetMenu(fileName = "EVT_NewVoidEvent", menuName = "Tanrinin Eli/Events/Void Event Channel")]
    public sealed class VoidEventChannelSO : ScriptableObject
    {
        public event Action Raised;

        public void Raise()
        {
            Raised?.Invoke();
        }

        public void ClearListeners()
        {
            Raised = null;
        }
    }
}
