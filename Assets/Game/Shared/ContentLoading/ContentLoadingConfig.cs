using UnityEngine;

namespace Shared.ContentLoading
{
    [CreateAssetMenu(menuName = "Configs/Shared/" + nameof(ContentLoadingConfig), fileName = nameof(ContentLoadingConfig))]
    public class ContentLoadingConfig : ScriptableObject
    {
        private const long BytesInKilobyte = 1024;
        private const long BytesInMegabyte = BytesInKilobyte * BytesInKilobyte;

        public float ShowDelay => _showDelay;
        public float RotationSpeed => _rotationSpeed;
        public float SizeRatio => _sizeRatio;
        public long CacheBudgetBytes => _cacheBudgetMegabytes * BytesInMegabyte;
        public long DefaultAssetSizeBytes => _defaultAssetSizeKilobytes * BytesInKilobyte;

        [SerializeField, Min(0f)] private float _showDelay = 0.1f;
        [SerializeField, Min(1f)] private float _rotationSpeed = 360f;
        [SerializeField, Range(0.1f, 1f)] private float _sizeRatio = 0.4f;
        [SerializeField, Min(0)] private int _cacheBudgetMegabytes = 128;
        [SerializeField, Min(0)] private int _defaultAssetSizeKilobytes = 256;
    }
}
