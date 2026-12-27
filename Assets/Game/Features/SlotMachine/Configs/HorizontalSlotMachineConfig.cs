using DG.Tweening;
using QCore.Tools.Mathematics;
using Shared.Tools.Mathematics;
using UnityEngine;

namespace Features.SlotMachine.Configs
{
    [CreateAssetMenu(menuName = "Configs/SlotMachines/Horizontal/" + nameof(HorizontalSlotMachineConfig), fileName = nameof(HorizontalSlotMachineConfig))]
    public class HorizontalSlotMachineConfig : ScriptableObject
    {
        public FloatRange DurationRange => _durationRange;
        public AnimationCurve SpinningCurve => _spinningCurve;
        public IntRange WinSlotPositionIndex => _winSlotPositionIndex;
        public float SettleDuration => _settleDuration;
        public Ease SettleEase => _settleEase;
        public float RevealGrowScale => _revealGrowScale;
        public float RevealInfoWidth => _revealInfoWidth;
        public float RevealMargin => _revealMargin;
        public float RevealDuration => _revealDuration;
        public Ease RevealEase => _revealEase;
        public float DimmedAlpha => _dimmedAlpha;
        public float MinInfoTextScale => _minInfoTextScale;
        public float SettleDeviationShare => _settleDeviationShare;

        [SerializeField] private FloatRange _durationRange;
        [SerializeField] private AnimationCurve _spinningCurve;
        [SerializeField] private IntRange _winSlotPositionIndex;
        [SerializeField, Min(0f)] private float _settleDuration = 0.35f;
        [SerializeField] private Ease _settleEase = Ease.InOutQuad;
        [SerializeField, Min(1f)] private float _revealGrowScale = 1.18f;
        [SerializeField, Min(0f)] private float _revealInfoWidth = 340f;
        [SerializeField, Min(0f)] private float _revealMargin = 8f;
        [SerializeField, Min(0f)] private float _revealDuration = 0.5f;
        [SerializeField] private Ease _revealEase = Ease.OutQuart;
        [SerializeField, Range(0f, 1f)] private float _dimmedAlpha = 0.3f;
        [SerializeField, Range(0f, 1f)] private float _minInfoTextScale = 0.66f;
        [SerializeField, Range(0f, 0.5f)] private float _settleDeviationShare = 0.4f;
    }
}