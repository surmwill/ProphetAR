using System;
using System.Collections.Generic;
using ProphetAR;
using UnityEngine;

namespace GameEventsNew
{
    public class GameEventProcessor
    {
        public static bool DebugShouldPrintGameEvents => PlayerPrefs.GetInt(DebugPrintGameEventsPlayerPrefKey) != 0;
        
        public event Action<string> OnGameEventInvoked;
        
        public const int HighPriority = 0;
        public const int DefaultPriority = 500;
        public const int LowPriority = 1000;
        
        public const string DebugPrintGameEventsPlayerPrefKey = "DebugPrintGameEvents";
        
        private const int DefaultListenerCapacity = 4;
        private const int DefaultPendingCallCapacity = 4;
        
        private readonly Dictionary<string, object> _messengersWithData = new();
        private readonly Dictionary<string, GameEventMessengerWithoutData> _messengersWithoutData = new();
        
        #region WITH_DATA
        
        public void PreCreateEventMessengerWithData<TData>(string eventName, int listenerCapacity, int pendingCallCapacity)
        {
            if (_messengersWithData.ContainsKey(eventName))
            {
                throw new InvalidOperationException($"Event {eventName} already exists");
            }
            
            GameEventMessengerWithData<TData> messengerWithData = new(eventName, listenerCapacity, pendingCallCapacity, OnAnyGameEventInvoked);
            _messengersWithData[eventName] = messengerWithData;
        }

        private GameEventMessengerWithData<TData> GetOrCreateEventMessengerWithData<TData>(string eventName)
        {
            GameEventMessengerWithData<TData> typedMessengerWithData = null;
            if (!_messengersWithData.TryGetValue(eventName, out object untypedMessengerWithData))
            {
                typedMessengerWithData = new GameEventMessengerWithData<TData>(eventName, DefaultListenerCapacity, DefaultPendingCallCapacity, OnAnyGameEventInvoked);
                _messengersWithData[eventName] = typedMessengerWithData;
            }
            else
            {
                typedMessengerWithData = untypedMessengerWithData as GameEventMessengerWithData<TData>;
                if (typedMessengerWithData == null)
                {
                    throw new InvalidOperationException(GetEventDataTypeMismatchErrorMessage(
                        eventName,
                        GetMessengerDataType(untypedMessengerWithData),
                        typeof(TData)));
                }
            }

            return typedMessengerWithData;
        }
        
        public void AddListener<TData>(string eventName, Action<TData> listener, int priority = DefaultPriority)
        {
            GetOrCreateEventMessengerWithData<TData>(eventName).AddListener(listener, priority);
        }

        public void RemoveListener<TData>(string eventName, Action<TData> listener)
        {
            if (!_messengersWithData.TryGetValue(eventName, out object untypedMessengerWithData))
            {
                Debug.LogWarning($"Event {eventName} does not exist");
                return;
            }
            
            GameEventMessengerWithData<TData> typedMessengerWithData = untypedMessengerWithData as GameEventMessengerWithData<TData>;
            if (typedMessengerWithData == null)
            {
                throw new InvalidOperationException(GetEventDataTypeMismatchErrorMessage(
                    eventName,
                    GetMessengerDataType(untypedMessengerWithData),
                    typeof(TData)));
            }
            
            typedMessengerWithData.RemoveListener(listener);
        }

        public void Invoke<TData>(string eventName, TData data)
        {
            if (!_messengersWithData.TryGetValue(eventName, out object untypedMessengerWithData))
            {
                Debug.LogWarning($"Event {eventName} does not exist");
                return;
            }
            
            GameEventMessengerWithData<TData> typedMessengerWithData = untypedMessengerWithData as GameEventMessengerWithData<TData>;
            if (typedMessengerWithData == null)
            {
                throw new InvalidOperationException(GetEventDataTypeMismatchErrorMessage(
                    eventName,
                    GetMessengerDataType(untypedMessengerWithData),
                    typeof(TData)));
            }
            
            typedMessengerWithData.Invoke(data);
        }

        private static string GetEventDataTypeMismatchErrorMessage(string eventName, Type expectedType, Type actualType)
        {
            return $"Event {eventName} passes a data type of {expectedType.Name} but was provided {actualType.Name}";
        }
        
        private static Type GetMessengerDataType(object untypedMessengerWithData)
        {
            return untypedMessengerWithData.GetType().GetGenericArguments()[0];
        }
        
        #endregion
        
        #region WITHOUT_DATA
        
        public void PreCreateEventMessengerWithoutData(string eventName, int listenerCapacity, int pendingCallCapacity)
        {
            if (_messengersWithoutData.ContainsKey(eventName))
            {
                throw new InvalidOperationException($"Event {eventName} already exists");
            }
            
            GameEventMessengerWithoutData messengerWithoutData = new(eventName, listenerCapacity, pendingCallCapacity, OnAnyGameEventInvoked);
            _messengersWithoutData[eventName] = messengerWithoutData;
        }
        
        private GameEventMessengerWithoutData GetOrCreateMessengerWithoutData(string eventName)
        {
            if (!_messengersWithoutData.TryGetValue(eventName, out GameEventMessengerWithoutData messengerWithoutData))
            {
                messengerWithoutData = new GameEventMessengerWithoutData(eventName, DefaultListenerCapacity, DefaultPendingCallCapacity, OnAnyGameEventInvoked);
                _messengersWithoutData[eventName] = messengerWithoutData;
            }

            return messengerWithoutData;
        }

        public void AddListener(string eventName, Action listener, int priority = DefaultPriority)
        {
            GetOrCreateMessengerWithoutData(eventName).AddListener(listener, priority);
        }

        public void RemoveListener(string eventName, Action listener)
        {
            if (!_messengersWithoutData.TryGetValue(eventName, out GameEventMessengerWithoutData messengerWithoutData))
            {
                Debug.LogWarning($"Event {eventName} does not exist");
                return;
            }
            
            messengerWithoutData.RemoveListener(listener);
        }

        public void Invoke(string eventName)
        {
            if (!_messengersWithoutData.TryGetValue(eventName, out GameEventMessengerWithoutData messengerWithoutData))
            {
                Debug.LogWarning($"Event {eventName} does not exist");
                OnAnyGameEventInvoked(eventName, 0, null);
                return;
            }
            
            messengerWithoutData.Invoke();
        }
        
        #endregion
        
        private void OnAnyGameEventInvoked(string eventName, int numListeners, IEnumerable<string> debugListenerNames)
        {
            if (DebugShouldPrintGameEvents)
            {
                Debug.Log($"[Game Event] \"{eventName}\" raised with {numListeners} listeners: {string.Join(",", debugListenerNames ?? Array.Empty<string>())}");   
            }
            
            OnGameEventInvoked?.Invoke(eventName);
        }
    }
}