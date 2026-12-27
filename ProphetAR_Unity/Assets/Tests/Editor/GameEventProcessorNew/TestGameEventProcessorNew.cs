using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using GameEventsNew;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace ProphetAR.Tests
{
    public class TestGameEventProcessorNew
    {
        /// <summary>
        /// Verifies that raising a typed data event delivers the payload to its registered listener.
        /// </summary>
        [Test]
        public void Invoke_TypedDataEvent_DeliversPayloadToListener()
        {
            GameEventProcessorNew processor = new();
            int receivedValue = 0;
            Action<int> listener = value => receivedValue = value;

            processor.AddListener("OnValueChanged", listener);
            processor.Invoke("OnValueChanged", 42);

            Assert.That(receivedValue, Is.EqualTo(42));
        }

        /// <summary>
        /// Verifies that raising a parameterless event invokes its registered listener.
        /// </summary>
        [Test]
        public void Invoke_NoDataEvent_InvokesListener()
        {
            GameEventProcessorNew processor = new();
            bool invoked = false;
            Action listener = () => invoked = true;

            processor.AddListener("OnTurnStarted", listener);
            processor.Invoke("OnTurnStarted");

            Assert.That(invoked, Is.True);
        }

        /// <summary>
        /// Verifies that multiple listeners registered with the same priority execute in FIFO order so the last added runs last.
        /// </summary>
        [Test]
        public void AddListener_SamePriority_ExecutesInFifoOrder()
        {
            GameEventProcessorNew processor = new();
            List<string> executionOrder = new();

            Action<int> first = _ => executionOrder.Add("first");
            Action<int> second = _ => executionOrder.Add("second");
            Action<int> third = _ => executionOrder.Add("third");

            processor.AddListener("OnOrderCheck", first, GameEventProcessorNew.DefaultPriority);
            processor.AddListener("OnOrderCheck", second, GameEventProcessorNew.DefaultPriority);
            processor.AddListener("OnOrderCheck", third, GameEventProcessorNew.DefaultPriority);

            processor.Invoke("OnOrderCheck", 1);

            Assert.That(executionOrder, Is.EqualTo(new[] { "first", "second", "third" }));
        }

        /// <summary>
        /// Verifies that listeners with lower numeric priority values fire before higher numeric priority values.
        /// </summary>
        [Test]
        public void AddListener_DifferentPriorities_LowerNumericPriorityFiresFirst()
        {
            GameEventProcessorNew processor = new();
            List<string> executionOrder = new();

            Action<int> lowPriority = _ => executionOrder.Add("low");
            Action<int> highPriority = _ => executionOrder.Add("high");

            processor.AddListener("OnPriorityCheck", lowPriority, GameEventProcessorNew.LowPriority);
            processor.AddListener("OnPriorityCheck", highPriority, GameEventProcessorNew.HighPriority);

            processor.Invoke("OnPriorityCheck", 1);

            Assert.That(executionOrder, Is.EqualTo(new[] { "high", "low" }));
        }

        /// <summary>
        /// Verifies that removing an earlier listener during dispatch does not throw a collection-modified exception and applies on subsequent invokes.
        /// </summary>
        [Test]
        public void Invoke_SecondListenerRemovesFirstListener_DoesNotThrowAndFlushesRemoval()
        {
            GameEventProcessorNew processor = new();
            int firstCallCount = 0;
            int secondCallCount = 0;

            Action<int> first = null;
            Action<int> second = null;

            first = _ => firstCallCount++;
            second = _ =>
            {
                secondCallCount++;
                processor.RemoveListener("OnSelfMutate", first);
            };

            processor.AddListener("OnSelfMutate", first);
            processor.AddListener("OnSelfMutate", second);

            Assert.DoesNotThrow(() => processor.Invoke("OnSelfMutate", 1));
            Assert.That(firstCallCount, Is.EqualTo(1));
            Assert.That(secondCallCount, Is.EqualTo(1));

            processor.Invoke("OnSelfMutate", 2);
            Assert.That(firstCallCount, Is.EqualTo(1));
            Assert.That(secondCallCount, Is.EqualTo(2));
        }

        /// <summary>
        /// Verifies that raising an existing event with a mismatched payload type throws an InvalidOperationException.
        /// </summary>
        [Test]
        public void Invoke_WrongPayloadType_ThrowsInvalidOperationException()
        {
            GameEventProcessorNew processor = new();
            Action<int> listener = _ => { };

            processor.AddListener("OnTypedEvent", listener);

            Assert.Throws<InvalidOperationException>(() => processor.Invoke("OnTypedEvent", "wrong-type"));
        }

        /// <summary>
        /// Verifies that raising unregistered parameterless or typed events does not throw.
        /// </summary>
        [Test]
        public void Invoke_UnregisteredEvent_DoesNotThrow()
        {
            GameEventProcessorNew processor = new();

            Assert.DoesNotThrow(() => processor.Invoke("OnMissingEvent"));
            Assert.DoesNotThrow(() => processor.Invoke("OnMissingTypedEvent", 123));
        }
        
        /// <summary>
        /// Verifies that adding a listener during dispatch does not fire it on the current invoke and flushes for the next invoke.
        /// </summary>
        [Test]
        public void Invoke_FirstListenerAddsSecondListener_DefersUntilNextInvoke()
        {
            GameEventProcessorNew processor = new();
            int firstCallCount = 0;
            int secondCallCount = 0;

            Action<int> second = _ => secondCallCount++;
            Action<int> first = _ =>
            {
                firstCallCount++;
                processor.AddListener("OnDeferredAdd", second);
            };

            processor.AddListener("OnDeferredAdd", first);

            processor.Invoke("OnDeferredAdd", 1);
            Assert.That(firstCallCount, Is.EqualTo(1));
            Assert.That(secondCallCount, Is.EqualTo(0));

            processor.Invoke("OnDeferredAdd", 2);
            Assert.That(firstCallCount, Is.EqualTo(2));
            Assert.That(secondCallCount, Is.EqualTo(1));
        }

        /// <summary>
        /// Verifies that pre-creating an event messenger with a duplicate name throws an InvalidOperationException.
        /// </summary>
        [Test]
        public void PreCreateEventMessenger_DuplicateName_ThrowsInvalidOperationException()
        {
            GameEventProcessorNew processor = new();

            processor.PreCreateEventMessengerWithData<int>("OnDuplicateEvent", 4, 4);

            Assert.Throws<InvalidOperationException>(() =>
                processor.PreCreateEventMessengerWithData<int>("OnDuplicateEvent", 4, 4));
        }

        /// <summary>
        /// Verifies that an exception thrown by one listener is isolated so remaining listeners still run and subsequent invokes work.
        /// </summary>
        [Test]
        public void Invoke_ThrowingListener_DoesNotStopRemainingListeners()
        {
            GameEventProcessorNew processor = new();
            int secondCallCount = 0;

            Action<int> throwing = _ => throw new InvalidOperationException("Listener boom");
            Action<int> healthy = _ => secondCallCount++;

            processor.AddListener("OnFaultyEvent", throwing, GameEventProcessorNew.HighPriority);
            processor.AddListener("OnFaultyEvent", healthy, GameEventProcessorNew.LowPriority);

            LogAssert.Expect(LogType.Exception, new Regex("InvalidOperationException"));
            Assert.DoesNotThrow(() => processor.Invoke("OnFaultyEvent", 1));
            Assert.That(secondCallCount, Is.EqualTo(1));

            LogAssert.Expect(LogType.Exception, new Regex("InvalidOperationException"));
            processor.Invoke("OnFaultyEvent", 2);
            Assert.That(secondCallCount, Is.EqualTo(2));
        }
    }
}
