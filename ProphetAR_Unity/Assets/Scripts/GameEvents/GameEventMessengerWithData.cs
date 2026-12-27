using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

using static GameEventsNew.GameEventProcessor;

namespace ProphetAR
{
    public class GameEventMessengerWithData<TData>
    {
        private readonly List<ListenerSlot> _listenerSlots;
        private readonly Dictionary<Action<TData>, int> _callbackByIndex;
        private readonly Queue<PendingCall> _pendingCalls;

        private readonly string _eventName;
        
        // Event name, num listeners, listener names
        private readonly Action<string, int, IEnumerable<string>> _onInvokedCallback;
        
        private long _sequence;
        private bool _dirty;
        private bool _isInvoking;

        public GameEventMessengerWithData(string eventName, int listenerCapacity, int pendingCallCapacity, Action<string, int, IEnumerable<string>> onInvokedCallback)
        {
            _listenerSlots = new(listenerCapacity);
            _callbackByIndex = new(listenerCapacity);
            _pendingCalls = new(pendingCallCapacity);

            _eventName = eventName;
            _onInvokedCallback = onInvokedCallback;
        }

        public void AddListener(Action<TData> callback, int priority)
        {
            if (_isInvoking)
            {
                _pendingCalls.Enqueue(new PendingCall(true, callback, priority));
                return;
            }
            
            if (callback == null)
            {
                Debug.LogWarning("Adding null callback. Skipping");
                return;
            }

            if (_callbackByIndex.ContainsKey(callback))
            {
                Debug.LogWarning("Callback already exists. Skipping");
                return;
            }
            
            int index = _listenerSlots.Count;
            _listenerSlots.Add(new ListenerSlot(callback, priority, _sequence++));
            _callbackByIndex[callback] = index;
            _dirty = true;
        }

        public void RemoveListener(Action<TData> callback)
        {
            if (_isInvoking)
            {
                _pendingCalls.Enqueue(new PendingCall(false, callback));
                return;
            }
            
            if (callback == null)
            {
                Debug.LogWarning("Removing null callback. Skipping");
                return;
            }

            if (!_callbackByIndex.Remove(callback, out int index))
            {
                Debug.LogWarning("Callback does not exist. Skipping");
                return;
            }

            int lastIndex = _listenerSlots.Count - 1;
            if (index < lastIndex)
            {
                ListenerSlot lastListener = _listenerSlots[lastIndex];
                _listenerSlots[index] = lastListener;
                _callbackByIndex[lastListener.Callback] = index;
            }
            
            _listenerSlots.RemoveAt(lastIndex);
            _dirty = true;
        }

        public void Invoke(TData data)
        {
            // Invocation
            _isInvoking = true;
            
            if (_dirty)
            {
                _listenerSlots.Sort((l1, l2) =>
                {
                    int p = l1.Priority.CompareTo(l2.Priority);
                    return p != 0 ? p : l1.Sequence.CompareTo(l2.Sequence);
                });
                
                _callbackByIndex.Clear();
                for (int i = 0; i < _listenerSlots.Count; i++)
                {
                    _callbackByIndex[_listenerSlots[i].Callback] = i;
                }

                _dirty = false;
            }
            
            foreach (ListenerSlot listenerSlot in _listenerSlots)
            {
                try
                {
                    listenerSlot.Callback?.Invoke(data);
                }
                catch (Exception e)
                {
                    Debug.LogException(e);
                }
            }
            
            _onInvokedCallback?.Invoke(
                _eventName, 
                _listenerSlots.Count,
                !DebugShouldPrintGameEvents ? null : _listenerSlots.Select(s => s.ListenerName));
            
            _isInvoking = false;   

            // Flush pending calls
            while (_pendingCalls.Count > 0)
            {
                PendingCall pendingCall = _pendingCalls.Dequeue();
                if (pendingCall.IsAddListenerCall)
                {
                    AddListener(pendingCall.Callback, pendingCall.AddListenerPriority);
                }
                else
                {
                    RemoveListener(pendingCall.Callback);
                }
            }
        }

        private struct PendingCall
        {
            public bool IsAddListenerCall { get; }
            
            public Action<TData> Callback { get; }
            
            public int AddListenerPriority { get; }

            public PendingCall(bool isAddListenerCall, Action<TData> callback, int? addListenerPriority = null)
            {
                Callback = callback;
                AddListenerPriority = addListenerPriority ?? 0;
                IsAddListenerCall = isAddListenerCall;
            }
        }

        private struct ListenerSlot
        {
            public int Priority { get; }
            
            public long Sequence { get; }
            
            public Action<TData> Callback { get; }
            
            public string ListenerName => Callback.Method.DeclaringType?.Name ?? "<unknown>";

            public ListenerSlot(Action<TData> callback, int priority, long sequence)
            {
                Priority = priority;
                Sequence = sequence;
                Callback = callback;
            }
        }
    }
}