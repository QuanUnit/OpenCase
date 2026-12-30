using UnityEngine;

namespace Features.Cases.Configs
{
    [CreateAssetMenu(menuName = "Configs/Cases/" + nameof(CaseSpinConfig), fileName = nameof(CaseSpinConfig))]
    public class CaseSpinConfig : ScriptableObject
    {
        public int MinCount => _minCount;
        public int MaxCount => _maxCount;
        public float SpinStagger => _spinStagger;
        public float ScrollMargin => _scrollMargin;
        public float RevealDelay => _revealDelay;
        public float DetailsDelay => _detailsDelay;
        public float InputUnlockDelay => _inputUnlockDelay;
        public float RespinFadeDuration => _respinFadeDuration;
        public float FreeEndLockDuration => _freeEndLockDuration;
        public float PortraitMinSlotHeight => _portraitMinSlotHeight;

        public float GetSpinScale(int count)
        {
            var index = Mathf.Clamp(count - 1, 0, _spinScalesByCount.Length - 1);

            return _spinScalesByCount[index];
        }

        public float GetPortraitSlotHeight(int count)
        {
            var index = Mathf.Clamp(count - 1, 0, _portraitSlotHeightsByCount.Length - 1);

            return _portraitSlotHeightsByCount[index];
        }

        [SerializeField, Min(1)] private int _minCount = 1;
        [SerializeField, Min(1)] private int _maxCount = 10;
        [SerializeField, Min(0f)] private float _spinStagger = 0.12f;
        [SerializeField] private float[] _spinScalesByCount = { 1f, 0.91f, 0.8f, 0.68f, 0.58f };
        [SerializeField] private float[] _portraitSlotHeightsByCount = { 277f, 251f, 222f, 188f, 161f };
        [SerializeField, Min(0f)] private float _portraitMinSlotHeight = 118f;
        [SerializeField, Min(0f)] private float _scrollMargin = 24f;
        [SerializeField, Min(0f)] private float _revealDelay = 0.15f;
        [SerializeField, Min(0f)] private float _detailsDelay = 0.4f;
        [SerializeField, Min(0f)] private float _inputUnlockDelay = 0.45f;
        [SerializeField, Min(0f)] private float _respinFadeDuration = 0.15f;
        [SerializeField, Min(0f)] private float _freeEndLockDuration = 0.6f;

        private void OnValidate()
        {
            _minCount = Mathf.Max(1, _minCount);
            _maxCount = Mathf.Max(_minCount, _maxCount);
        }
    }
}
