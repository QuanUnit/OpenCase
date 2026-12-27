using System.Collections.Generic;
using Features.Inventory.Data;
using Features.Skins.Data;
using Shared.UI.Layout.Orientation;
using UnityEngine;
using UnityEngine.Serialization;

namespace Features.Inventory.Configs
{
    [CreateAssetMenu(menuName = "Configs/Inventory/" + nameof(SkinRevealConfig), fileName = nameof(SkinRevealConfig))]
    public class SkinRevealConfig : ScriptableObject
    {
        public float StartDelay => _startDelay;
        public float CascadeStep => _cascadeStep;
        public float ChromeFadeDuration => _chromeFadeDuration;
        public int SellBurstCount => _sellBurstCount;
        public float AppearDuration => _appearDuration;
        public float AppearStartScale => _appearStartScale;
        public float RevealAppearShare => _revealAppearShare;
        public float GlowRiseDuration => _glowRiseDuration;
        public float AfterglowFadeDuration => _afterglowFadeDuration;
        public float BeamAlpha => _beamAlpha;
        public float BeamFadeDuration => _beamFadeDuration;
        public float RaysAlpha => _raysAlpha;
        public float RaysFadeDuration => _raysFadeDuration;
        public float RaysStartScale => _raysStartScale;
        public int BurstSparkCount => _burstSparkCount;
        public float FlashPeakAlpha => _flashPeakAlpha;
        public float PriceCountDuration => _priceCountDuration;
        public float ValueDelay => _valueDelay;
        public float ValueRiseOffset => _valueRiseOffset;
        public float ActionsRiseOffset => _actionsRiseOffset;
        public float RiseDuration => _riseDuration;
        public string InputCountFormat => _inputCountFormat;
        public string GainFormat => _gainFormat;
        public string LossFormat => _lossFormat;
        public string ValueArrow => _valueArrow;

        [SerializeField] private List<float> _cardScalesByCount = new List<float> { 1.15f, 1f, 1f, 0.9f, 0.85f };
        [SerializeField, Min(0f)] private float _portraitCardScale = 1.3f;
        [SerializeField] private float _startDelay = 0.25f;
        [SerializeField] private float _cascadeStep = 0.16f;
        [SerializeField] private float _chromeFadeDuration = 0.3f;
        [SerializeField] private int _sellBurstCount = 12;

        [Header("Appear")]
        [SerializeField, Min(0f)] private float _appearDuration = 0.26f;
        [SerializeField, Min(0f)] private float _appearStartScale = 0.86f;
        [SerializeField, Range(0f, 1f)] private float _revealAppearShare = 0.4f;

        [Header("Reveal")]
        [SerializeField, Range(0f, 1f)] private float _mediumGlowAlpha = 0.5f;
        [SerializeField, Range(0f, 1f)] private float _loudGlowAlpha = 0.75f;
        [SerializeField, Min(0f)] private float _glowRiseDuration = 0.15f;
        [SerializeField, Range(0f, 1f)] private float _mediumAfterglowAlpha = 0.2f;
        [SerializeField, Range(0f, 1f)] private float _loudAfterglowAlpha = 0.35f;
        [SerializeField, Min(0f)] private float _afterglowFadeDuration = 0.9f;
        [SerializeField, Range(0f, 1f)] private float _beamAlpha = 0.4f;
        [SerializeField, Min(0f)] private float _beamFadeDuration = 0.7f;
        [SerializeField, Min(0f)] private float _mediumRingScale = 2.2f;
        [SerializeField, Min(0f)] private float _loudRingScale = 3.4f;
        [SerializeField, Min(0f)] private float _mediumRingDuration = 0.65f;
        [SerializeField, Min(0f)] private float _loudRingDuration = 0.9f;
        [SerializeField, Range(0f, 1f)] private float _raysAlpha = 0.55f;
        [SerializeField, Min(0f)] private float _raysFadeDuration = 1.2f;
        [SerializeField, Min(0f)] private float _raysStartScale = 0.7f;
        [SerializeField, Min(0)] private int _burstSparkCount = 90;
        [SerializeField, Range(0f, 1f)] private float _flashPeakAlpha = 0.14f;
        [FormerlySerializedAs("_valueCountDuration")]
        [SerializeField, Min(0f)] private float _priceCountDuration = 0.6f;
        [SerializeField, Min(0f)] private float _valueDelay = 0.25f;
        [SerializeField] private float _valueRiseOffset = 10f;
        [SerializeField, Min(0f)] private float _mediumActionsDelay = 0.4f;
        [SerializeField, Min(0f)] private float _loudActionsDelay = 0.65f;
        [SerializeField] private float _actionsRiseOffset = 16f;
        [SerializeField, Min(0f)] private float _riseDuration = 0.32f;

        [Header("Texts")]
        [SerializeField] private string _upgradeCaption = "UPGRADE SUCCESS";
        [SerializeField] private string _contractCaption = "CONTRACT SIGNED";
        [SerializeField] private string _inputCountFormat = "{0} SKINS · {1}";
        [SerializeField] private string _gainFormat = "+{0}";
        [SerializeField] private string _lossFormat = "-{0}";
        [SerializeField] private string _valueArrow = " → ";

        public float GetCardScale(int count, LayoutOrientation orientation)
        {
            if (orientation == LayoutOrientation.Portrait)
            {
                return _portraitCardScale;
            }

            var index = Mathf.Clamp(count - 1, 0, _cardScalesByCount.Count - 1);

            return _cardScalesByCount[index];
        }

        public float GetGlowAlpha(SkinCardLoudness loudness)
        {
            return SelectByLoudness(loudness, 0f, _mediumGlowAlpha, _loudGlowAlpha);
        }

        public float GetAfterglowAlpha(SkinCardLoudness loudness)
        {
            return SelectByLoudness(loudness, 0f, _mediumAfterglowAlpha, _loudAfterglowAlpha);
        }

        public float GetRingScale(SkinCardLoudness loudness)
        {
            return SelectByLoudness(loudness, 0f, _mediumRingScale, _loudRingScale);
        }

        public float GetRingDuration(SkinCardLoudness loudness)
        {
            return SelectByLoudness(loudness, 0f, _mediumRingDuration, _loudRingDuration);
        }

        public float GetActionsDelay(SkinCardLoudness loudness)
        {
            return SelectByLoudness(loudness, _mediumActionsDelay, _mediumActionsDelay, _loudActionsDelay);
        }

        public string GetCaption(SkinRevealKind kind)
        {
            return kind == SkinRevealKind.Upgrade ? _upgradeCaption : _contractCaption;
        }

        private float SelectByLoudness(SkinCardLoudness loudness, float quiet, float medium, float loud)
        {
            switch (loudness)
            {
                case SkinCardLoudness.Loud:
                    return loud;
                case SkinCardLoudness.Medium:
                    return medium;
                default:
                    return quiet;
            }
        }
    }
}
