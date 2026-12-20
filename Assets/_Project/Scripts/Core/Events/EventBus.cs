using System;
using System.Collections.Generic;

namespace TanrininEli.Core.Events
{
    /// <summary>
    /// Sistemler arasi gevsek bagli (decoupled) haberlesme saglayan tip-guvenli Yayin/Abone (Pub/Sub) merkezi.
    /// </summary>
    public sealed class EventBus
    {
        public static EventBus Global { get; } = new EventBus();

        private readonly Dictionary<Type, List<Delegate>> _subscribers = new Dictionary<Type, List<Delegate>>();

        public EventSubscription Subscribe<TEvent>(Action<TEvent> handler) where TEvent : struct, IGameEvent
        {
            if (handler == null)
            {
                throw new ArgumentNullException(nameof(handler));
            }

            Type eventType = typeof(TEvent);
            if (!_subscribers.TryGetValue(eventType, out List<Delegate> handlers))
            {
                handlers = new List<Delegate>(4);
                _subscribers[eventType] = handlers;
            }

            if (!handlers.Contains(handler))
            {
                handlers.Add(handler);
            }

            return new EventSubscription(() => Unsubscribe(handler));
        }

        public void Unsubscribe<TEvent>(Action<TEvent> handler) where TEvent : struct, IGameEvent
        {
            if (handler == null)
            {
                return;
            }

            Type eventType = typeof(TEvent);
            if (!_subscribers.TryGetValue(eventType, out List<Delegate> handlers))
            {
                return;
            }

            handlers.Remove(handler);
            if (handlers.Count == 0)
            {
                _subscribers.Remove(eventType);
            }
        }

        public void Publish<TEvent>(in TEvent gameEvent) where TEvent : struct, IGameEvent
        {
            Type eventType = typeof(TEvent);
            if (!_subscribers.TryGetValue(eventType, out List<Delegate> handlers) || handlers.Count == 0)
            {
                return;
            }

            // Yayin sirasinda yeni abonelik/cikis yapilmasi durumuna karsi guvenli kopya uzerinden donulur.
            Delegate[] snapshot = handlers.ToArray();
            for (int i = 0; i < snapshot.Length; i++)
            {
                if (snapshot[i] is Action<TEvent> typedHandler)
                {
                    typedHandler.Invoke(gameEvent);
                }
            }
        }

        public int GetSubscriberCount<TEvent>() where TEvent : struct, IGameEvent
        {
            return _subscribers.TryGetValue(typeof(TEvent), out List<Delegate> handlers) ? handlers.Count : 0;
        }

        public void ClearAll()
        {
            _subscribers.Clear();
        }
    }
}
