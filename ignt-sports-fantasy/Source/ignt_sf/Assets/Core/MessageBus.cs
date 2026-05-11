using System;
using System.Collections.Generic;
using UnityEngine;

public static class MessageBus
{
    private readonly struct NameKey : IEquatable<NameKey>
    {
        public readonly string Channel;
        public readonly string EventName;

        public NameKey(string channel, string eventName)
        {
            Channel = channel ?? "Default";
            EventName = eventName ?? string.Empty;
        }

        public bool Equals(NameKey other) =>
            string.Equals(Channel, other.Channel, StringComparison.Ordinal) &&
            string.Equals(EventName, other.EventName, StringComparison.Ordinal);

        public override bool Equals(object obj) => obj is NameKey other && Equals(other);

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 23 + (Channel?.GetHashCode() ?? 0);
                hash = hash * 23 + (EventName?.GetHashCode() ?? 0);
                return hash;
            }
        }

        public override string ToString() => $"{Channel}/{EventName}";
    }

    private readonly struct EventKey : IEquatable<EventKey>
    {
        public readonly string Channel;
        public readonly string EventName;
        public readonly Type PayloadType;

        public EventKey(string channel, string eventName, Type payloadType)
        {
            Channel = channel ?? "Default";
            EventName = eventName ?? string.Empty;
            PayloadType = payloadType ?? typeof(void);
        }

        public bool Equals(EventKey other) =>
            string.Equals(Channel, other.Channel, StringComparison.Ordinal) &&
            string.Equals(EventName, other.EventName, StringComparison.Ordinal) &&
            PayloadType == other.PayloadType;

        public override bool Equals(object obj) => obj is EventKey other && Equals(other);

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 23 + (Channel?.GetHashCode() ?? 0);
                hash = hash * 23 + (EventName?.GetHashCode() ?? 0);
                hash = hash * 23 + (PayloadType?.GetHashCode() ?? 0);
                return hash;
            }
        }

        public override string ToString() => $"{Channel}/{EventName}<{PayloadType?.Name ?? "null"}>";
    }

    // Maps (Channel+Event+PayloadType) -> List of Listeners
    private static readonly Dictionary<EventKey, List<Delegate>> _listeners = new();
    
    // Maps Subscriber Instance -> List of (EventKey, Handler) for cleanup
    private static readonly Dictionary<object, List<(EventKey key, Delegate handler)>> _instanceMap = new();

    // Failsafe: Ensures (Channel+Event) is consistently used with a single payload type.
    private static readonly Dictionary<NameKey, Type> _eventPayloadType = new();

    // Set to true to see logs in the Editor
    public static bool ShowDebugLogs = false;

    /// <summary>
    /// Connects a function to an event.
    /// </summary>
    /// <param name="subscriber">The object listening (usually 'this').</param>
    /// <param name="eventName">The string name of the event.</param>
    /// <param name="handler">The function to run when the event occurs.</param>
    /// <param name="channel">Optional namespace to isolate events.</param>
    public static void Subscribe<T>(this object subscriber, string eventName, Action<T> handler, string channel = "Default")
    {
        if (subscriber == null || handler == null) return;
        if (string.IsNullOrEmpty(eventName))
        {
#if UNITY_EDITOR
            if (ShowDebugLogs)
                Debug.LogWarning("<color=yellow>[MessageBus]</color> Subscribe called with null/empty eventName. Ignored.");
#endif
            return;
        }

        var nameKey = new NameKey(channel, eventName);
        if (!TryClaimPayloadType(nameKey, typeof(T), "Subscribe"))
            return;

        var key = new EventKey(channel, eventName, typeof(T));

        if (!_listeners.TryGetValue(key, out var list))
        {
            list = new List<Delegate>();
            _listeners[key] = list;
        }

        // Prevent duplicate subscriptions (common source of "why is my handler firing twice?")
        if (!list.Contains(handler))
            list.Add(handler);

        // Track subscription against the object for easy unsubscribe
        if (!_instanceMap.TryGetValue(subscriber, out var tracker))
        {
            tracker = new List<(EventKey, Delegate)>();
            _instanceMap[subscriber] = tracker;
        }
        
        // Keep tracker in sync with listeners (avoid duplicates)
        if (!tracker.Contains((key, handler)))
            tracker.Add((key, handler));

#if UNITY_EDITOR
        if (ShowDebugLogs)
            Debug.Log($"<color=green>[MessageBus]</color> {subscriber.GetType().Name} subscribed to <b>{eventName}</b> (Channel: {channel}, Payload: {typeof(T).Name})");
#endif
    }

    /// <summary>
    /// Disconnects all events registered by this specific object.
    /// MUST be called in OnDisable or OnDestroy.
    /// </summary>
    public static void UnsubscribeAll(this object subscriber)
    {
        if (subscriber == null || !_instanceMap.TryGetValue(subscriber, out var tracker)) 
            return;

        foreach (var (key, handler) in tracker)
        {
            if (_listeners.TryGetValue(key, out var list))
            {
                list.Remove(handler);
                // Prune empty lists to free memory
                if (list.Count == 0)
                {
                    _listeners.Remove(key);
                    TryReleasePayloadType(new NameKey(key.Channel, key.EventName));
                }
            }
        }

        _instanceMap.Remove(subscriber);

#if UNITY_EDITOR
        if (ShowDebugLogs)
            Debug.Log($"<color=orange>[MessageBus]</color> {subscriber.GetType().Name} unsubscribed from all events.");
#endif
    }

    /// <summary>
    /// Broadcasts an event to all subscribers.
    /// </summary>
    public static void Raise<T>(string eventName, T payload, string channel = "Default")
    {
        if (string.IsNullOrEmpty(eventName)) return;

        var nameKey = new NameKey(channel, eventName);
        if (!TryClaimPayloadType(nameKey, typeof(T), "Raise"))
            return;

        var key = new EventKey(channel, eventName, typeof(T));

        if (!_listeners.TryGetValue(key, out var list)) return;

#if UNITY_EDITOR
        if (ShowDebugLogs)
            Debug.Log($"<color=cyan>[MessageBus]</color> Raising <b>{eventName}</b> (Channel: {channel}, Payload: {typeof(T).Name})");
#endif

        // Iterate backwards to allow safe modification during iteration
        for (int i = list.Count - 1; i >= 0; i--)
        {
            try
            {
                // Safety Check: If the object was destroyed by Unity but not unsubscribed, 
                // the Delegate.Target might still exist as a C# object but be invalid in Unity.
                var del = list[i];
                if (del.Target is UnityEngine.Object unityObj && unityObj == null)
                {
                    list.RemoveAt(i);
                    RemoveTracking(del.Target, key, del);
                    continue;
                }

                if (del is Action<T> action)
                {
                    action.Invoke(payload);
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"<color=red>[MessageBus Error]</color> Event: {eventName} | Error: {e.Message}\n{e.StackTrace}");
            }
        }

        // Prune empty list after auto-cleanup
        if (list.Count == 0)
        {
            _listeners.Remove(key);
            TryReleasePayloadType(new NameKey(key.Channel, key.EventName));
        }
    }

    /// <summary>
    /// Nuke option: Clears everything. Use when changing scenes.
    /// </summary>
    public static void ClearAll()
    {
        _listeners.Clear();
        _instanceMap.Clear();
        _eventPayloadType.Clear();
    }

    private static bool TryClaimPayloadType(NameKey nameKey, Type payloadType, string operation)
    {
        if (_eventPayloadType.TryGetValue(nameKey, out var existing) && existing != payloadType)
        {
            Debug.LogError(
                $"<color=red>[MessageBus]</color> Payload type mismatch on <b>{nameKey}</b> during <b>{operation}</b>. " +
                $"Expected <b>{existing.Name}</b> but got <b>{payloadType.Name}</b>. " +
                "Fix by using a different eventName/channel, or make all usages share the same payload type.");
            return false;
        }

        _eventPayloadType[nameKey] = payloadType;
        return true;
    }

    private static void TryReleasePayloadType(NameKey nameKey)
    {
        // If the same (Channel/Event) still exists in listeners (for any payload type), keep the claim.
        foreach (var existingKey in _listeners.Keys)
        {
            if (string.Equals(existingKey.Channel, nameKey.Channel, StringComparison.Ordinal) &&
                string.Equals(existingKey.EventName, nameKey.EventName, StringComparison.Ordinal))
            {
                return;
            }
        }

        _eventPayloadType.Remove(nameKey);
    }

    private static void RemoveTracking(object subscriber, EventKey key, Delegate handler)
    {
        if (subscriber == null) return;
        if (!_instanceMap.TryGetValue(subscriber, out var tracker)) return;

        for (int j = tracker.Count - 1; j >= 0; j--)
        {
            var entry = tracker[j];
            if (entry.key.Equals(key) && Equals(entry.handler, handler))
                tracker.RemoveAt(j);
        }

        if (tracker.Count == 0)
            _instanceMap.Remove(subscriber);
    }
}
