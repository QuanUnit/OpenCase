using System.Collections.Generic;
using Kernel.Flow.States;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Kernel.Tests.EditMode
{
    public class ResettingProgressStateTests
    {
        [Test]
        public void Reset_DisablesAutoSaveBeforeDelete()
        {
            var callOrder = new List<string>();
            var autoSaver = new FakeAutoSaver(callOrder);
            var saveService = new FakeSaveService(callOrder, null);
            var panelsService = new FakeUIPanelsService(callOrder);
            var state = new ResettingProgressState(autoSaver, saveService, panelsService);

            var reset = state.Reset();

            CollectionAssert.AreEqual(new[] { "disable" }, callOrder);

            autoSaver.CompleteDisable();
            var result = reset.GetAwaiter().GetResult();

            Assert.AreEqual(true, result);
            CollectionAssert.AreEqual(new[] { "disable", "delete", "close" }, callOrder);
        }

        [Test]
        public void Reset_DeleteThrows_ReturnsFalseAndKeepsHub()
        {
            LogAssert.Expect(LogType.Error, new Regex("Progress reset aborted"));
            var callOrder = new List<string>();
            var autoSaver = new FakeAutoSaver(callOrder);
            var saveService = new FakeSaveService(callOrder, null) { ThrowOnDelete = true };
            var panelsService = new FakeUIPanelsService(callOrder);
            var state = new ResettingProgressState(autoSaver, saveService, panelsService);

            var reset = state.Reset();
            autoSaver.CompleteDisable();
            var result = reset.GetAwaiter().GetResult();

            Assert.AreEqual(false, result);
            CollectionAssert.AreEqual(new[] { "disable", "delete" }, callOrder);
        }
    }
}
