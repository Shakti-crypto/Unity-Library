namespace Shakti.Core.EventBus
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using UnityEngine;

    public static class EventBus
    {
        public static Dictionary<Type, Delegate> _listeners = new();

        public static void Raise(IEvent @event)
        {
            Type type = @event.GetType();
            if (_listeners.TryGetValue(type, out Delegate action))
            {
                action?.DynamicInvoke(@event);
            }
        }

        public static void Subscribe<T>(Action<T> callback) where T : IEvent
        {
            Type type = typeof(T);
            if (_listeners.ContainsKey(type))
            {
                _listeners[type] = Delegate.Combine(_listeners[type], callback);
            }
            else
            {
                _listeners.Add(type, callback);
            }
        }

        public static void Unsubscribe<T>(Action<T> callback) where T : IEvent
        {
            Type type = typeof(T);
            if (_listeners.ContainsKey(type))
            {
                _listeners[type] = Delegate.Remove(_listeners[type], callback);
            }
        }

    }

}