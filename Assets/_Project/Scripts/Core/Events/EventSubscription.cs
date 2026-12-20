using System;

namespace TanrininEli.Core.Events
{
    /// <summary>
    /// EventBus aboneligini IDisposable kalibiyla guvenli sekilde sonlandirir.
    /// </summary>
    public readonly struct EventSubscription : IDisposable
    {
        private readonly Action _unsubscribe;

        public EventSubscription(Action unsubscribe)
        {
            _unsubscribe = unsubscribe;
        }

        public void Dispose()
        {
            _unsubscribe?.Invoke();
        }
    }
}
