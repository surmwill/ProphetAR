using System;
using System.Collections.Generic;
using ProphetAR;

namespace GameEventsNew
{
    public class GameEventProcessorNew
    {
        public const int HighPriority = 0;
        public const int DefaultPriority = 500;
        public const int LowPriority = 1000;
        
        private readonly Dictionary<Type, object> _typedMessengers = new();
        private readonly GameEventMessengerWithoutData _untypedMessenger = new();

        private GameEventMessengerWithData<TData> GetOrCreateTypedMessenger<TData>()
        {
            Type key  = typeof(TData);
            GameEventMessengerWithData<TData> typedMessenger = null;
            
            if (!_typedMessengers.TryGetValue(key, out object untypedMessenger))
            {
                typedMessenger = new GameEventMessengerWithData<TData>();
                _typedMessengers[key] = typedMessenger;
            }
            else
            {
                typedMessenger = (GameEventMessengerWithData<TData>) untypedMessenger;
            }

            return typedMessenger;
        }
        
        public void AddListener<TData>(Action<TData> listener, int priority = DefaultPriority)
        {
            GetOrCreateTypedMessenger<TData>().AddListener(listener, priority);
        }

        public void RemoveListener<TData>(Action<TData> listener)
        {
            GetOrCreateTypedMessenger<TData>().RemoveListener(listener);
        }

        public void Invoke<TData>(TData data)
        {
            GetOrCreateTypedMessenger<TData>().Invoke(data);
        }

        public void AddListener(Action listener, int priority = DefaultPriority)
        {
            _untypedMessenger.AddListener(listener, priority);
        }

        public void RemoveListener(Action listener)
        {
            _untypedMessenger.RemoveListener(listener);
        }

        public void Invoke()
        {
            _untypedMessenger.Invoke();
        }
    }
}