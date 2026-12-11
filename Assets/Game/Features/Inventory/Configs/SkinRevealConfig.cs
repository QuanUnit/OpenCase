using System.Collections.Generic;
using UnityEngine;

namespace Features.Inventory.Configs
{
    [CreateAssetMenu(menuName = "Configs/Inventory/" + nameof(SkinRevealConfig), fileName = nameof(SkinRevealConfig))]
    public class SkinRevealConfig : ScriptableObject
    {
        public float StartDelay => _startDelay;
        public float CascadeStep => _cascadeStep;
        public float ChromeFadeDuration => _chromeFadeDuration;
        public float BeamFadeDuration => _beamFadeDuration;
        public float BeamAlpha => _beamAlpha;
        public float BeamTopOffset => _beamTopOffset;
        public float RaysAlpha => _raysAlpha;
        public float RaysFadeDuration => _raysFadeDuration;
        public int LoudBurstCount => _loudBurstCount;
        public int SellBurstCount => _sellBurstCount;

        [SerializeField] private List<float> _cardScalesByCount = new List<float> { 1.15f, 1f, 1f, 0.9f, 0.85f };
        [SerializeField] private float _startDelay = 0.2f;
        [SerializeField] private float _cascadeStep = 0.16f;
        [SerializeField] private float _chromeFadeDuration = 0.3f;
        [SerializeField] private float _beamFadeDuration = 0.5f;
        [SerializeField, Range(0f, 1f)] private float _beamAlpha = 0.55f;
        [SerializeField] private float _beamTopOffset = 160f;
        [SerializeField, Range(0f, 1f)] private float _raysAlpha = 0.07f;
        [SerializeField] private float _raysFadeDuration = 0.6f;
        [SerializeField] private int _loudBurstCount = 28;
        [SerializeField] private int _sellBurstCount = 12;

        public float GetCardScale(int count)
        {
            var index = Mathf.Clamp(count - 1, 0, _cardScalesByCount.Count - 1);

            return _cardScalesByCount[index];
        }
    }
}
