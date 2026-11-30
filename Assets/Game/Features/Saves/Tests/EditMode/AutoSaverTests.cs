using System.Collections.Generic;
using System.Text.RegularExpressions;
using Cysharp.Threading.Tasks;
using Features.Saves.Services;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Features.Saves.Tests.EditMode
{
    public class AutoSaverTests
    {
        private FakeSaveSection _section;
        private FakeAutoSaveService _saveService;
        private FakeSaveClock _clock;
        private AutoSaver _autoSaver;

        [SetUp]
        public void SetUp()
        {
            _section = new FakeSaveSection();
            _saveService = new FakeAutoSaveService();
            _clock = new FakeSaveClock();

            var config = new SaveConfigBuilder().WithMinInterval(1f).Build();

            _autoSaver = new AutoSaver(
                new List<ISaveWriter> { _section },
                _saveService,
                config,
                _clock);
        }

        [TearDown]
        public void TearDown()
        {
            _autoSaver.Dispose();
        }

        [Test]
        public void LateTick_Disabled_DoesNotSave()
        {
            _section.RaiseChanged();

            _autoSaver.LateTick();

            Assert.AreEqual(0, _saveService.SaveCount);
        }

        [Test]
        public void LateTick_NoChanges_DoesNotSave()
        {
            _autoSaver.Enable();

            _autoSaver.LateTick();

            Assert.AreEqual(0, _saveService.SaveCount);
        }

        [Test]
        public void LateTick_FirstChange_SavesSameFrame()
        {
            _autoSaver.Enable();
            _section.RaiseChanged();

            _autoSaver.LateTick();

            Assert.AreEqual(1, _saveService.SaveCount);
        }

        [Test]
        public void LateTick_ChangesWithinInterval_Coalesced()
        {
            _autoSaver.Enable();
            _section.RaiseChanged();
            _autoSaver.LateTick();
            _saveService.CompleteSave();

            _clock.Now = 0.5f;
            _section.RaiseChanged();
            _autoSaver.LateTick();

            Assert.AreEqual(1, _saveService.SaveCount);

            _clock.Now = 1f;
            _autoSaver.LateTick();

            Assert.AreEqual(2, _saveService.SaveCount);
        }

        [Test]
        public void LateTick_WhileWriting_DoesNotStartSecond()
        {
            _autoSaver.Enable();
            _section.RaiseChanged();
            _autoSaver.LateTick();

            _clock.Now = 5f;
            _section.RaiseChanged();
            _autoSaver.LateTick();

            Assert.AreEqual(1, _saveService.SaveCount);

            _saveService.CompleteSave();
            _autoSaver.LateTick();

            Assert.AreEqual(2, _saveService.SaveCount);
        }

        [Test]
        public void Enable_StartsClean()
        {
            _section.RaiseChanged();

            _autoSaver.Enable();
            _autoSaver.LateTick();

            Assert.AreEqual(0, _saveService.SaveCount);
        }

        [Test]
        public void Disable_WhileWriting_CompletesAfterWrite()
        {
            _autoSaver.Enable();
            _section.RaiseChanged();
            _autoSaver.LateTick();

            var task = _autoSaver.Disable();

            Assert.AreEqual(UniTaskStatus.Pending, task.Status);

            _saveService.CompleteSave();

            Assert.AreEqual(UniTaskStatus.Succeeded, task.Status);

            _clock.Now = 5f;
            _section.RaiseChanged();
            _autoSaver.LateTick();

            Assert.AreEqual(1, _saveService.SaveCount);
        }

        [Test]
        public void ImmediateChange_BeforeInterval_SavesOnNextTick()
        {
            _autoSaver.Enable();
            _section.RaiseChanged();
            _autoSaver.LateTick();
            _saveService.CompleteSave();

            _clock.Now = 0.1f;
            _section.RaiseChanged(SaveUrgency.Immediate);
            _autoSaver.LateTick();

            Assert.AreEqual(2, _saveService.SaveCount);
        }

        [Test]
        public void RegularChange_BeforeInterval_DoesNotSave()
        {
            _autoSaver.Enable();
            _section.RaiseChanged();
            _autoSaver.LateTick();
            _saveService.CompleteSave();

            _clock.Now = 0.1f;
            _section.RaiseChanged(SaveUrgency.Regular);
            _autoSaver.LateTick();

            Assert.AreEqual(1, _saveService.SaveCount);
        }

        [Test]
        public void Checkpoint_WhenDirty_SavesOnNextTick()
        {
            _autoSaver.Enable();
            _section.RaiseChanged();
            _autoSaver.LateTick();
            _saveService.CompleteSave();

            _clock.Now = 0.1f;
            _section.RaiseChanged();
            _autoSaver.Request();
            _autoSaver.LateTick();

            Assert.AreEqual(2, _saveService.SaveCount);
        }

        [Test]
        public void Checkpoint_WhenClean_DoesNotSave()
        {
            _autoSaver.Enable();
            _section.RaiseChanged();
            _autoSaver.LateTick();
            _saveService.CompleteSave();

            _clock.Now = 5f;
            _autoSaver.Request();
            _autoSaver.LateTick();

            Assert.AreEqual(1, _saveService.SaveCount);
        }

        [Test]
        public void ImmediateChange_WhileWriting_SavesAfterWriteFinishes()
        {
            _autoSaver.Enable();
            _section.RaiseChanged();
            _autoSaver.LateTick();

            _clock.Now = 0.1f;
            _section.RaiseChanged(SaveUrgency.Immediate);
            _autoSaver.LateTick();

            Assert.AreEqual(1, _saveService.SaveCount);

            _saveService.CompleteSave();
            _autoSaver.LateTick();

            Assert.AreEqual(2, _saveService.SaveCount);
        }

        [Test]
        public void Enable_AfterUrgentWhileDisabled_DoesNotSaveImmediately()
        {
            _autoSaver.Enable();
            _section.RaiseChanged();
            _autoSaver.LateTick();
            _saveService.CompleteSave();

            var task = _autoSaver.Disable();

            Assert.AreEqual(UniTaskStatus.Succeeded, task.Status);

            _section.RaiseChanged(SaveUrgency.Immediate);
            _autoSaver.Enable();

            _clock.Now = 0.1f;
            _section.RaiseChanged();
            _autoSaver.LateTick();

            Assert.AreEqual(1, _saveService.SaveCount);
        }

        [Test]
        public void ImmediateChange_WhenDisabled_DoesNotSave()
        {
            _section.RaiseChanged(SaveUrgency.Immediate);
            _autoSaver.Request();

            _autoSaver.LateTick();

            Assert.AreEqual(0, _saveService.SaveCount);
        }

        [Test]
        public void Save_Throws_RaisesDirtyAgain()
        {
            _saveService.ShouldThrow = true;
            _autoSaver.Enable();
            _section.RaiseChanged();

            LogAssert.Expect(LogType.Error, new Regex("Autosave failed"));
            _autoSaver.LateTick();

            Assert.AreEqual(1, _saveService.SaveCount);

            _clock.Now = 1f;
            LogAssert.Expect(LogType.Error, new Regex("Autosave failed"));
            _autoSaver.LateTick();

            Assert.AreEqual(2, _saveService.SaveCount);
        }
    }
}
