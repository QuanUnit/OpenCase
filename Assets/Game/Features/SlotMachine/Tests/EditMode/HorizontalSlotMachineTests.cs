using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using Features.Skins.Data;
using Features.SlotMachine.Data;
using Features.SlotMachine.UI;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace Features.SlotMachine.Tests.EditMode
{
    public class HorizontalSlotMachineTests
    {
        private const string PrefabPath = "Assets/Game/Features/SlotMachine/Content/Prefabs/HorizontalSkinsSlotMachine.prefab";
        private const float PortraitWidth = 572f;
        private const float LandscapeWidth = 1600f;
        private const float MachineHeight = 268f;
        private const int WaitFramesCount = 10;

        private readonly Dictionary<Slot, SkinId> _shownIds = new Dictionary<Slot, SkinId>();

        private GameObject _canvas;
        private HorizontalSlotMachine _slotMachine;
        private int _definedSlotsCount;

        [SetUp]
        public void SetUp()
        {
            _canvas = new GameObject("Canvas", typeof(Canvas));
            _slotMachine = Object.Instantiate(AssetDatabase.LoadAssetAtPath<HorizontalSlotMachine>(PrefabPath), _canvas.transform);
            _definedSlotsCount = 0;
            _shownIds.Clear();
        }

        [TearDown]
        public void TearDown()
        {
            _slotMachine.StopSpin();
            Object.DestroyImmediate(_canvas);
        }

        [Test]
        public void RelayoutIdle_WindowGrows_FillsNewWidthAndKeepsCenterSlot()
        {
            SetWidth(PortraitWidth);
            _slotMachine.FillIdle(DefineSlot, ConfigureSlot);
            var portraitSlots = GetActiveSlots();
            var centerSlot = portraitSlots[portraitSlots.Count / 2];

            SetWidth(LandscapeWidth);
            _slotMachine.RelayoutIdle();

            var slots = GetActiveSlots();

            Assert.That(slots.Count, Is.GreaterThan(portraitSlots.Count));
            Assert.That(slots[slots.Count / 2], Is.SameAs(centerSlot));
            Assert.That(GetOffsetFromPointer(centerSlot), Is.EqualTo(0f).Within(0.01f));
        }

        [Test]
        public void RelayoutIdle_WindowShrinks_ReleasesSideSlots()
        {
            SetWidth(PortraitWidth);
            _slotMachine.FillIdle(DefineSlot, ConfigureSlot);
            var expectedCount = GetActiveSlots().Count;

            SetWidth(LandscapeWidth);
            _slotMachine.FillIdle(DefineSlot, ConfigureSlot);
            var centerSlot = GetActiveSlots()[GetActiveSlots().Count / 2];

            SetWidth(PortraitWidth);
            _slotMachine.RelayoutIdle();

            Assert.That(GetActiveSlots().Count, Is.EqualTo(expectedCount));
            Assert.That(GetActiveSlots()[expectedCount / 2], Is.SameAs(centerSlot));
            Assert.That(GetOffsetFromPointer(centerSlot), Is.EqualTo(0f).Within(0.01f));
        }

        [UnityTest]
        public IEnumerator CompleteSpin_WaitingBeforeTween_FinishesWithWinSkin()
        {
            var winId = CreateId("Win");

            SetWidth(PortraitWidth);
            var spin = StartSpin(winId);
            SetWidth(LandscapeWidth);
            _slotMachine.CompleteSpin();

            yield return WaitForSpin(spin);

            Assert.That(spin.Status, Is.EqualTo(UniTaskStatus.Succeeded));
            Assert.That(_shownIds[_slotMachine.WinSlot], Is.EqualTo(winId));
            Assert.That(GetOffsetFromPointer(_slotMachine.WinSlot), Is.EqualTo(0f).Within(0.01f));
            AssertWinSlotCentered();
        }

        [UnityTest]
        public IEnumerator CompleteSpin_RunningTween_FinishesOnceOnWinSlot()
        {
            var winId = CreateId("Win");

            SetWidth(PortraitWidth);
            var spin = StartSpin(winId);

            for (var frame = 0; frame < WaitFramesCount && _slotMachine.IsSpinning == false; frame++)
            {
                yield return null;
            }

            Assert.That(_slotMachine.IsSpinning, Is.True);
            Assert.That(spin.Status, Is.EqualTo(UniTaskStatus.Pending));

            _slotMachine.CompleteSpin();

            yield return WaitForSpin(spin);

            var winSlot = _slotMachine.WinSlot;

            Assert.That(spin.Status, Is.EqualTo(UniTaskStatus.Succeeded));
            Assert.That(_slotMachine.IsSpinning, Is.False);
            Assert.That(_shownIds[winSlot], Is.EqualTo(winId));
            AssertWinSlotCentered();

            _slotMachine.CompleteSpin();

            Assert.That(_slotMachine.WinSlot, Is.SameAs(winSlot));
            AssertWinSlotCentered();
        }

        [UnityTest]
        public IEnumerator CompleteSpin_AfterIdleRelayout_FinishesWithWinSkin()
        {
            var winId = CreateId("Win");

            SetWidth(PortraitWidth);
            _slotMachine.FillIdle(DefineSlot, ConfigureSlot);
            SetWidth(LandscapeWidth);
            _slotMachine.RelayoutIdle();
            SetWidth(PortraitWidth);
            _slotMachine.RelayoutIdle();

            var spin = StartSpin(winId);
            _slotMachine.CompleteSpin();

            yield return WaitForSpin(spin);

            Assert.That(_shownIds[_slotMachine.WinSlot], Is.EqualTo(winId));
            AssertWinSlotCentered();
        }

        [UnityTest]
        public IEnumerator CompleteSpin_StoppedReel_KeepsWinSlotAndFillsNewWidth()
        {
            var winId = CreateId("Win");

            SetWidth(PortraitWidth);
            var spin = StartSpin(winId);
            _slotMachine.CompleteSpin();

            yield return WaitForSpin(spin);

            var winSlot = _slotMachine.WinSlot;
            var portraitCount = GetActiveSlots().Count;

            SetWidth(LandscapeWidth);
            _slotMachine.CompleteSpin();

            Assert.That(_slotMachine.WinSlot, Is.SameAs(winSlot));
            Assert.That(_shownIds[winSlot], Is.EqualTo(winId));
            Assert.That(GetActiveSlots().Count, Is.GreaterThan(portraitCount));
            AssertWinSlotCentered();
        }

        [UnityTest]
        public IEnumerator RelayoutRevealed_BothDirections_KeepsWinSlotUnderPointer()
        {
            var winId = CreateId("Win");

            SetWidth(LandscapeWidth);
            var spin = StartSpin(winId);
            _slotMachine.CompleteSpin();

            yield return WaitForSpin(spin);

            var winSlot = _slotMachine.WinSlot;

            SetWidth(PortraitWidth);
            var portraitSize = _slotMachine.RelayoutRevealed(SlotRevealMode.PortraitSingle);

            Assert.That(_slotMachine.WinSlot, Is.SameAs(winSlot));
            Assert.That(portraitSize.Size.x, Is.EqualTo(PortraitWidth - 16f).Within(0.01f));
            Assert.That(((RectTransform)winSlot.transform).rect.width, Is.EqualTo(portraitSize.Size.x).Within(0.01f));
            AssertWinSlotCentered();

            SetWidth(LandscapeWidth);
            var landscapeSize = _slotMachine.RelayoutRevealed(SlotRevealMode.Landscape);

            Assert.That(_slotMachine.WinSlot, Is.SameAs(winSlot));
            Assert.That(landscapeSize.Size.x, Is.EqualTo(656.24f).Within(0.01f));
            AssertWinSlotCentered();
        }

        private void AssertWinSlotCentered()
        {
            var slots = GetActiveSlots();

            Assert.That(slots.IndexOf(_slotMachine.WinSlot), Is.EqualTo(slots.Count / 2));
            Assert.That(GetOffsetFromPointer(_slotMachine.WinSlot), Is.EqualTo(0f).Within(0.01f));
        }

        private UniTask StartSpin(SkinId winId)
        {
            return _slotMachine.Spin(new SlotData(winId), DefineSlot, ConfigureSlot).Preserve();
        }

        private IEnumerator WaitForSpin(UniTask spin)
        {
            for (var frame = 0; frame < WaitFramesCount && spin.Status == UniTaskStatus.Pending; frame++)
            {
                yield return null;
            }
        }

        private void SetWidth(float width)
        {
            ((RectTransform)_slotMachine.transform).sizeDelta = new Vector2(width, MachineHeight);
        }

        private List<Slot> GetActiveSlots()
        {
            return _slotMachine.GetComponentsInChildren<Slot>()
                .OrderBy(slot => slot.transform.GetSiblingIndex())
                .ToList();
        }

        private float GetOffsetFromPointer(Slot slot)
        {
            var content = (RectTransform)slot.transform.parent;
            UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(content);

            var rect = (RectTransform)slot.transform;
            var center = rect.TransformPoint(rect.rect.center);

            return _slotMachine.transform.InverseTransformPoint(center).x;
        }

        private SlotData DefineSlot()
        {
            _definedSlotsCount++;

            return new SlotData(CreateId($"Filler{_definedSlotsCount}"));
        }

        private void ConfigureSlot(Slot slot, SlotData slotData)
        {
            _shownIds[slot] = slotData.ItemId;
        }

        private SkinId CreateId(string name)
        {
            return new SkinId($"Skin_{name}");
        }
    }
}
