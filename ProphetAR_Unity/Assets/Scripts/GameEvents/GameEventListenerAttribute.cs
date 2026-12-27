using System;

namespace ProphetAR
{
    /// <summary>
    /// Marks a method or class as a listener for game events for descriptive purposes.
    /// </summary>
    [AttributeUsage(AttributeTargets.Method, Inherited = false, AllowMultiple = true)]
    public sealed class GameEventListenerAttribute : Attribute
    {
        /// <summary>
        /// Event name this listener responds to
        /// </summary>
        public string EventName { get; }
        
        public GameEventListenerAttribute(string eventName)
        {
            EventName = eventName;
        }
    }
}