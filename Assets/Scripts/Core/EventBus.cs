using System;
using System.Collections.Generic;

namespace Valhail.Core
{
    public class EventBus
    {
        readonly Dictionary<Type, List<Delegate>> _handlers = new();

        public void Subscribe<T>(Action<T> handler)
        {
            var type = typeof(T);
            if (!_handlers.TryGetValue(type, out var list))
                _handlers[type] = list = new List<Delegate>();
            list.Add(handler);
        }

        public void Unsubscribe<T>(Action<T> handler)
        {
            if (_handlers.TryGetValue(typeof(T), out var list))
                list.Remove(handler);
        }

        public void Publish<T>(T evt)
        {
            if (!_handlers.TryGetValue(typeof(T), out var list) || list.Count == 0)
                return;
            // snapshot prevents issues if a handler unsubscribes during iteration
            var snapshot = list.ToArray();
            foreach (var handler in snapshot)
                ((Action<T>)handler).Invoke(evt);
        }
    }
}
