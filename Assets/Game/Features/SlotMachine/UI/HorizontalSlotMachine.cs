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
        public event Action<HorizontalSlotMachine, Slot> SpinCompleted;

        public bool IsSpinning => _spinTween != null;
        
        [SerializeField] private HorizontalSlotMachineConfig _slotMachineConfig;
        [SerializeField] private Slot _slotPrefab;
        [SerializeField] private Transform _slotsViewport;
        [SerializeField] private Transform _pointer;

        private Vector2 _startViewportAnchoredPosition;
        private List<Slot> _createdSlots = new List<Slot>();
        
        private ComponentPool<Slot> _slotsPool;
        private Tween _spinTween;
        private CancellationTokenSource _cts;

        private void Awake()
        {
            _startViewportAnchoredPosition = ((RectTransform)_slotsViewport).anchoredPosition;
        }

        public async UniTask Spin(SlotData winSlotData, DefineSecondarySlotAction defineSecondarySlotAction,
            ConfigureSlotAction configureSlotAction, ExtraData extraData = default)
        {
            if (IsSpinning == true)
            {
                throw new InvalidOperationException("Slot machine is spinning already");
            }
            
            var winSlotPositionIndex = _slotMachineConfig.WinSlotPositionIndex.Random();
            var totalSlotsCount = _slotMachineConfig.TotalSlotsCount.Random();

            if (extraData.FillViewportAfterWinSlot == true)
            {
                totalSlotsCount = Mathf.Max(totalSlotsCount, winSlotPositionIndex + 1 + GetSlotsCountToFillViewportHalf());
            }

            CreateSlots(winSlotData, totalSlotsCount, winSlotPositionIndex, 
                defineSecondarySlotAction, configureSlotAction);

            var winSlot = _createdSlots[winSlotPositionIndex];

            _cts = new CancellationTokenSource();

            await UniTask.Yield(cancellationToken: _cts.Token);

            LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)_slotsViewport);
            
            var isSpinCompleted = false;

            _spinTween = GetSpinTween(winSlot, extraData);
            _spinTween.OnComplete(() => isSpinCompleted = true);
            await _spinTween.AwaitForComplete(cancellationToken: _cts.Token);

            if (isSpinCompleted == false)
            {
                return;
            }

            _cts.Dispose();
            _cts = null;
            _spinTween = null;

            winSlot.PlayWin();
            SpinCompleted?.Invoke(this, winSlot);
        }
        
        public void Prewarm()
        {
            var fillCount = _slotMachineConfig.WinSlotPositionIndex.Max + 1 + GetSlotsCountToFillViewportHalf();
            var count = Mathf.Max(_slotMachineConfig.TotalSlotsCount.Max, fillCount);

            EnsurePool().Prewarm(count);
        }

        public void StopSpin()
        {
            _spinTween?.Kill();
            _spinTween = null;
            _cts?.Cancel();
            _cts?.Dispose();
            _cts = null;
        }

        public void StopSpinAndClear()
        {
            StopSpin();

            foreach (var slot in _createdSlots)
            {
                _slotsPool.Release(slot);
            }

            _createdSlots.Clear();
        }

        private int GetSlotsCountToFillViewportHalf()
        {
            var viewportHalfWidth = ((RectTransform)_slotsViewport.parent).rect.width * 0.5f;
            var slotWidth = ((RectTransform)_slotPrefab.transform).rect.width;
            var slotStep = slotWidth + _slotsViewport.GetComponent<HorizontalLayoutGroup>().spacing;

            return Mathf.CeilToInt(viewportHalfWidth / slotStep) + 1;
        }

        private Tween GetSpinTween(Slot winSlot, ExtraData extraData)
        {
            var winSlotTransform = (RectTransform)winSlot.transform;
            
            var scaledSize = new Vector2(
                winSlotTransform.sizeDelta.x,
                winSlotTransform.sizeDelta.y
            );
            
            var halfSize = scaledSize.x / 2;
            var deviation = Random.Range(-halfSize, halfSize);
            
            ((RectTransform)_slotsViewport).anchoredPosition = _startViewportAnchoredPosition;
            
            var localWinSlotPos = _slotsViewport.InverseTransformPoint(winSlotTransform.position);
            var localPointerPos = _slotsViewport.InverseTransformPoint(_pointer.position);

            var xDelta = Mathf.Abs(localWinSlotPos.x - localPointerPos.x);
            var duration = _slotMachineConfig.DurationRange.GetRandom() + extraData.AdditionalSpinDuration;

            _slotsViewport.localPosition += Vector3.right * deviation;
            
            return _slotsViewport.DOLocalMoveX(_slotsViewport.localPosition.x - xDelta, duration)
                .SetEase(_slotMachineConfig.SpinningCurve);
        }

        private void CreateSlots(SlotData winSlotData, int totalSlotsCount, int winSlotPositionIndex, 
            DefineSecondarySlotAction defineSecondarySlotAction, ConfigureSlotAction configureSlotAction)
        {
            var pool = EnsurePool();

            for (var i = 0; i < totalSlotsCount; i++)
            {
                var slot = pool.Get(_slotsViewport);

                if (i == winSlotPositionIndex)
                {
                    configureSlotAction.Invoke(slot, winSlotData);
                }
                else
                {
                    configureSlotAction.Invoke(slot, defineSecondarySlotAction.Invoke());
                }

                _createdSlots.Add(slot);
            }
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
            public bool FillViewportAfterWinSlot;

            public ExtraData(float additionalSpinDuration)
            {
                AdditionalSpinDuration = additionalSpinDuration;
                FillViewportAfterWinSlot = false;
            }

            public ExtraData(float additionalSpinDuration, bool fillViewportAfterWinSlot)
            {
                AdditionalSpinDuration = additionalSpinDuration;
                FillViewportAfterWinSlot = fillViewportAfterWinSlot;
            }
        }
    }

    public delegate SlotData DefineSecondarySlotAction();
    
    public delegate void ConfigureSlotAction(Slot slot, SlotData slotData);
}