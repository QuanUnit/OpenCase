using System.Collections.Generic;
using Features.Saves.Data;
using Kernel.Flow.States;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Kernel.Tests.EditMode
{
    public class LoadingSaveStateTests
    {
        [Test]
        public void LoadSave_NoSave_ReturnsFalseAndDoesNotApply()
        {
            var callOrder = new List<string>();
            var saveService = new FakeSaveService(callOrder, null);
            var state = new LoadingSaveState(saveService);

            var loaded = state.LoadSave().GetAwaiter().GetResult();

            Assert.AreEqual(false, loaded);
            Assert.AreEqual(0, saveService.ApplyCount);
        }

        [Test]
        public void LoadSave_HasSave_AppliesAndReturnsTrue()
        {
            var callOrder = new List<string>();
            var data = new GameSaveData();
            var saveService = new FakeSaveService(callOrder, data);
            var state = new LoadingSaveState(saveService);

            var loaded = state.LoadSave().GetAwaiter().GetResult();

            Assert.AreEqual(true, loaded);
            Assert.AreSame(data, saveService.AppliedData);
            CollectionAssert.AreEqual(new[] { "load", "apply" }, callOrder);
        }

        [Test]
        public void LoadSave_ApplyThrows_ReturnsFalse()
        {
            LogAssert.Expect(LogType.Error, new Regex("Save apply failed"));
            var callOrder = new List<string>();
            var saveService = new FakeSaveService(callOrder, new GameSaveData()) { ThrowOnApply = true };
            var state = new LoadingSaveState(saveService);

            var loaded = state.LoadSave().GetAwaiter().GetResult();

            Assert.AreEqual(false, loaded);
        }
    }
}
