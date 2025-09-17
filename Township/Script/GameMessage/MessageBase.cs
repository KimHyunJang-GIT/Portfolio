using System;
using System.Reflection;
using System.Collections.Generic;

using UnityEngine.Events;

namespace GameLogic.Message
{
    public abstract class MessageBase
    {
        private Dictionary<Type, UnityEventBase> mEvents = new();
        public T AddEvent<T>() where T : UnityEventBase, new()
        {
            var type = typeof(T);
            if (!mEvents.ContainsKey(type))
                mEvents[type] = new T();

            return mEvents[type] as T;
        }

        public T GetEvent<T>() where T : UnityEventBase
        {
            mEvents.TryGetValue(typeof(T), out var evt);
            return evt as T;
        }

        public void RemoveAllListeners()
        {
            foreach (var evt in mEvents.Values)
                evt?.RemoveAllListeners();

            mEvents.Clear();
        }
    }
}
