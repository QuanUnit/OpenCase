using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Features.SlotMachine.Configs;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;
using Features.SlotMachine.Data;
using Shared.Tools.Pooling;

namespace Features.SlotMachine.UI
{
    public class HorizontalSlotMachine : MonoBehaviour
    {
        public bool IsSpinning => _spinTween != null;
        public Slot WinSlot { get; private set; }
        public bool IsIdle { get; private set; }

        [SerializeField] private HorizontalSlotMachineConfig _slotMachineConfig;
        [SerializeField] private Slot _slotPrefab;
        [SerializeField] private RectTransform _slotsViewport;
        [SerializeField] private Transform _pointer;
        [SerializeField] private CanvasGroup _pointerGroup;
        [SerializeField, Min(0f)] private float _pointerFadeDuration = 0.25f;

        private readonly List<Slot> _createdSlots = new List<Slot>();

        private ComponentPool<Slot> _slotsPool;
        private Tween _spinTween;
        private Sequence _revealSequence;
        private CancellationTokenSource _cts;
        private int _centeredSlotIndex;

        private Vector2 SlotDesignSize => new Vector2(_slotPrefab.LayoutElement.preferredWidth, _slotPrefab.LayoutElement.preferredHeight);

        public void FillIdle(DefineSecondarySlotAction defineSecondarySlotAction, ConfigureSlotAction configureSlotAction)
        {
            StopSpinAndClear();

            var viewportHalfCount = GetSlotsCountToFillViewportHalf();

            AppendSlots(viewportHalfCount * 2 + 1, defineSecondarySlotAction, configureSlotAction);

            _centeredSlotIndex = viewportHalfCount;
            SetViewportX(GetCenteredViewportX(_centeredSlotIndex));
            IsIdle = true;
        }

        public async UniTask Spin(SlotData winSlotData, DefineSecondarySlotAction defineSecondarySlotAction,
            ConfigureSlotAction configureSlotAction, ExtraData extraData = default)
        {
            if (IsSpinning == true)
            {
                throw new InvalidOperationException("Slot machine is spinning already");
            }

            if (IsIdle == false)
            {
                FillIdle(defineSecondarySlotAction, configureSlotAction);
            }

            IsIdle = false;

            var winSlotPositionIndex = _centeredSlotIndex + _slotMachineConfig.WinSlotPositionIndex.Random();
            var totalSlotsCount = winSlotPositionIndex + 1 + GetSlotsCountToFillViewportHalf();

            AppendSlots(winSlotPositionIndex - _createdSlots.Count, defineSecondarySlotAction, configureSlotAction);
            AppendSlot(winSlotData, configureSlotAction);
            AppendSlots(totalSlotsCount - _createdSlots.Count, defineSecondarySlotAction, configureSlotAction);

            var winSlot = _createdSlots[winSlotPositionIndex];

            _cts = new CancellationTokenSource();

            await UniTask.Yield(cancellationToken: _cts.Token);

            LayoutRebuilder.ForceRebuildLayoutImmediate(_slotsViewport);

            var isSpinCompleted = false;

            _spinTween = GetSpinTween(winSlotPositionIndex, extraData);
            _spinTween.OnComplete(() => isSpinCompleted = true);
            await _spinTween.AwaitForComplete(cancellationToken: _cts.Token);

            if (isSpinCompleted == false)
            {
                return;
            }

            _cts.Dispose();
            _cts = null;
            _spinTween = null;

            _centeredSlotIndex = winSlotPositionIndex;
            WinSlot = winSlot;
        }

        public SlotRevealSize RevealWinSlot()
        {
            var revealSize = SlotRevealLayout.Calculate(SlotDesignSize, _slotMachineConfig.RevealGrowScale, _slotMachineConfig.RevealInfoWidth);
            var winLayoutElement = WinSlot.LayoutElement;
            var duration = _slotMachineConfig.RevealDuration;
            var ease = _slotMachineConfig.RevealEase;

            foreach (var slot in _createdSlots)
            {
                if (slot != WinSlot)
                {
                    slot.SetDimmed(true);
                }
            }

            _revealSequence?.Kill();
            _revealSequence = DOTween.Sequence()
                .Join(DOTween.To(() => winLayoutElement.preferredWidth, width => winLayoutElement.preferredWidth = width, revealSize.Size.x, duration).SetEase(ease))
                .Join(DOTween.To(() => winLayoutElement.preferredHeight, height => winLayoutElement.preferredHeight = height, revealSize.Size.y, duration).SetEase(ease))
                .Join(_slotsViewport.DOLocalMoveX(_slotsViewport.localPosition.x + revealSize.ViewportShift, duration).SetEase(ease))
                .Join(DOTween.To(() => _pointerGroup.alpha, alpha => _pointerGroup.alpha = alpha, 0f, _pointerFadeDuration))
                .SetLink(gameObject);

            return revealSize;
        }

        public void Prewarm()
        {
            var viewportHalfCount = GetSlotsCountToFillViewportHalf();
            var count = viewportHalfCount + _slotMachineConfig.WinSlotPositionIndex.Max + 1 + viewportHalfCount;

            EnsurePool().Prewarm(count);
        }

        public void StopSpin()
        {
            _spinTween?.Kill();
            _spinTween = null;
            _revealSequence?.Kill();
            _revealSequence = null;
            _cts?.Cancel();
            _cts?.Dispose();
            _cts = null;
        }

        public void StopSpinAndClear()
        {
            StopSpin();

            foreach (var slot in _createdSlots)
            {
                slot.ResetState();
                _slotsPool.Release(slot);
            }

            _createdSlots.Clear();
            _pointerGroup.alpha = 1f;
            WinSlot = null;
            IsIdle = false;
        }

        private int GetSlotsCountToFillViewportHalf()
        {
            var viewportHalfWidth = ((RectTransform)_slotsViewport.parent).rect.width * 0.5f;
            var slotStep = SlotDesignSize.x + GetSpacing();

            return Mathf.CeilToInt(viewportHalfWidth / slotStep) + 1;
        }

        private float GetSpacing()
        {
            return _slotsViewport.GetComponent<HorizontalLayoutGroup>().spacing;
        }

        private float GetCenteredViewportX(int slotIndex)
        {
            var layoutGroup = _slotsViewport.GetComponent<HorizontalLayoutGroup>();
            var slotWidth = SlotDesignSize.x;
            var contentLeft = -_slotsViewport.pivot.x * _slotsViewport.rect.width;
            var slotCenter = contentLeft + layoutGroup.padding.left + slotIndex * (slotWidth + layoutGroup.spacing) + slotWidth * 0.5f;
            var pointerX = _slotsViewport.parent.InverseTransformPoint(_pointer.position).x;

            return pointerX - slotCenter;
        }

        private void SetViewportX(float x)
        {
            var position = _slotsViewport.localPosition;
            position.x = x;
            _slotsViewport.localPosition = position;
        }

        private Tween GetSpinTween(int winSlotPositionIndex, ExtraData extraData)
        {
            var targetX = GetCenteredViewportX(winSlotPositionIndex);
            var maxDeviation = SlotDesignSize.x * _slotMachineConfig.SettleDeviationShare;
            var deviation = Random.Range(-maxDeviation, maxDeviation);
            var duration = _slotMachineConfig.DurationRange.GetRandom() + extraData.AdditionalSpinDuration;

            return DOTween.Sequence()
                .Append(_slotsViewport.DOLocalMoveX(targetX + deviation, duration).SetEase(_slotMachineConfig.SpinningCurve))
                .Append(_slotsViewport.DOLocalMoveX(targetX, _slotMachineConfig.SettleDuration).SetEase(_slotMachineConfig.SettleEase))
                .SetLink(gameObject);
        }

        private void AppendSlots(int count, DefineSecondarySlotAction defineSecondarySlotAction, ConfigureSlotAction configureSlotAction)
        {
            for (var index = 0; index < count; index++)
            {
                AppendSlot(defineSecondarySlotAction.Invoke(), configureSlotAction);
            }
        }

        private void AppendSlot(SlotData slotData, ConfigureSlotAction configureSlotAction)
        {
            var slot = EnsurePool().Get(_slotsViewport);

            slot.ResetState();
            configureSlotAction.Invoke(slot, slotData);

            _createdSlots.Add(slot);
        }

        private ComponentPool<Slot> EnsurePool()
        {
            _slotsPool ??= new ComponentPool<Slot>(_slotPrefab, _slotsViewport);

            return _slotsPool;
        }

        private void OnDisable()
        {
            StopSpin();
        }

        public struct ExtraData
        {
            public float AdditionalSpinDuration;

            public ExtraData(float additionalSpinDuration)
            {
                AdditionalSpinDuration = additionalSpinDuration;
            }
        }
    }

    public delegate SlotData DefineSecondarySlotAction();

    public delegate void ConfigureSlotAction(Slot slot, SlotData slotData);
}
