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
using Shared.Tools.UI;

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

        private readonly List<Slot> _liveSlots = new List<Slot>();
        private readonly List<SlotData> _slotsData = new List<SlotData>();

        private ComponentPool<Slot> _slotsPool;
        private Tween _spinTween;
        private Sequence _revealSequence;
        private CancellationTokenSource _cts;
        private ConfigureSlotAction _configureSlotAction;
        private int _centeredSlotIndex;
        private int _firstIndex;
        private float _scroll;
        private float _baseViewportX;

        private Vector2 SlotDesignSize => new Vector2(_slotPrefab.LayoutElement.preferredWidth, _slotPrefab.LayoutElement.preferredHeight);

        public void FillIdle(DefineSecondarySlotAction defineSecondarySlotAction, ConfigureSlotAction configureSlotAction)
        {
            StopSpinAndClear();

            _configureSlotAction = configureSlotAction;

            var viewportHalfCount = GetSlotsCountToFillViewportHalf();
            var windowCount = viewportHalfCount * 2 + 1;

            for (var index = 0; index < windowCount; index++)
            {
                var slotData = defineSecondarySlotAction.Invoke();

                _slotsData.Add(slotData);
                AppendLiveSlot(slotData);
            }

            _centeredSlotIndex = viewportHalfCount;
            _baseViewportX = GetCenteredViewportX(viewportHalfCount);
            ApplyViewportX();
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
            _configureSlotAction = configureSlotAction;

            var viewportHalfCount = (_liveSlots.Count - 1) / 2;
            var winSlotPositionIndex = _centeredSlotIndex + _slotMachineConfig.WinSlotPositionIndex.Random();
            var totalSlotsCount = winSlotPositionIndex + 1 + viewportHalfCount;

            while (_slotsData.Count < winSlotPositionIndex)
            {
                _slotsData.Add(defineSecondarySlotAction.Invoke());
            }

            _slotsData.Add(winSlotData);

            while (_slotsData.Count < totalSlotsCount)
            {
                _slotsData.Add(defineSecondarySlotAction.Invoke());
            }

            _cts = new CancellationTokenSource();

            await UniTask.Yield(cancellationToken: _cts.Token);

            LayoutRebuilder.ForceRebuildLayoutImmediate(_slotsViewport);
            _baseViewportX = GetCenteredViewportX(viewportHalfCount);
            ApplyViewportX();

            var isSpinCompleted = false;

            _spinTween = GetSpinTween(winSlotPositionIndex - viewportHalfCount, extraData);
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
            WinSlot = _liveSlots[winSlotPositionIndex - _firstIndex];
        }

        public SlotRevealSize RevealWinSlot()
        {
            var revealSize = SlotRevealLayout.Calculate(SlotDesignSize, _slotMachineConfig.RevealGrowScale, _slotMachineConfig.RevealInfoWidth);
            var winLayoutElement = WinSlot.LayoutElement;
            var duration = _slotMachineConfig.RevealDuration;
            var ease = _slotMachineConfig.RevealEase;

            foreach (var slot in _liveSlots)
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

            EnsurePool().Prewarm(viewportHalfCount * 2 + 1);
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

            foreach (var slot in _liveSlots)
            {
                slot.ResetState();
                _slotsPool.Release(slot);
            }

            _liveSlots.Clear();
            _slotsData.Clear();
            _firstIndex = 0;
            _scroll = 0f;
            _pointerGroup.alpha = 1f;
            WinSlot = null;
            IsIdle = false;
        }

        private int GetSlotsCountToFillViewportHalf()
        {
            var viewportHalfWidth = ((RectTransform)_slotsViewport.parent).rect.width * 0.5f;

            return Mathf.CeilToInt(viewportHalfWidth / GetStep()) + 1;
        }

        private float GetStep()
        {
            return SlotDesignSize.x + GetSpacing();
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

        private void ApplyViewportX()
        {
            var position = _slotsViewport.localPosition;
            position.x = _baseViewportX - (_scroll - _firstIndex * GetStep());
            _slotsViewport.localPosition = position;
        }

        private Tween GetSpinTween(int targetFirstIndex, ExtraData extraData)
        {
            var targetScroll = targetFirstIndex * GetStep();
            var maxDeviation = SlotDesignSize.x * _slotMachineConfig.SettleDeviationShare;
            var deviation = Random.Range(-maxDeviation, maxDeviation);
            var duration = _slotMachineConfig.DurationRange.GetRandom() + extraData.AdditionalSpinDuration;

            return DOTween.Sequence()
                .Append(DOTween.To(() => _scroll, SetScroll, targetScroll + deviation, duration).SetEase(_slotMachineConfig.SpinningCurve))
                .Append(DOTween.To(() => _scroll, SetScroll, targetScroll, _slotMachineConfig.SettleDuration).SetEase(_slotMachineConfig.SettleEase))
                .SetLink(gameObject);
        }

        private void SetScroll(float scroll)
        {
            _scroll = scroll;
            ApplyScroll();
        }

        private void ApplyScroll()
        {
            var windowCount = _liveSlots.Count;
            var newFirstIndex = ReelWindowMath.GetFirstIndex(_scroll, GetStep(), _slotsData.Count, windowCount);
            var delta = newFirstIndex - _firstIndex;

            if (Mathf.Abs(delta) >= windowCount)
            {
                for (var index = 0; index < windowCount; index++)
                {
                    ConfigureLiveSlot(_liveSlots[index], newFirstIndex + index);
                }
            }
            else if (delta > 0)
            {
                for (var step = 0; step < delta; step++)
                {
                    var slot = _liveSlots[0];

                    _liveSlots.RemoveAt(0);
                    _liveSlots.Add(slot);
                    slot.transform.SetAsLastSibling();
                    ConfigureLiveSlot(slot, _firstIndex + windowCount + step);
                }
            }
            else if (delta < 0)
            {
                for (var step = 0; step < -delta; step++)
                {
                    var slot = _liveSlots[windowCount - 1];

                    _liveSlots.RemoveAt(windowCount - 1);
                    _liveSlots.Insert(0, slot);
                    slot.transform.SetAsFirstSibling();
                    ConfigureLiveSlot(slot, _firstIndex - 1 - step);
                }
            }

            _firstIndex = newFirstIndex;
            ApplyViewportX();
        }

        private void ConfigureLiveSlot(Slot slot, int dataIndex)
        {
            slot.ResetState();
            _configureSlotAction.Invoke(slot, _slotsData[dataIndex]);
        }

        private void AppendLiveSlot(SlotData slotData)
        {
            var slot = EnsurePool().Get(_slotsViewport);

            slot.transform.SetAsLastSibling();
            slot.ResetState();
            _configureSlotAction.Invoke(slot, slotData);

            _liveSlots.Add(slot);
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
