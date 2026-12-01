using UnityEngine;

namespace Shared.ContentLoading
{
    [CreateAssetMenu(menuName = "Configs/Shared/" + nameof(ContentLoadingConfig), fileName = nameof(ContentLoadingConfig))]
    public class ContentLoadingConfig : ScriptableObject
    {
        public float ShowDelay => _showDelay;
        public float RotationSpeed => _rotationSpeed;
        public float SizeRatio => _sizeRatio;

        [SerializeField, Min(0f)] private float _showDelay = 0.1f;
        [SerializeField, Min(1f)] private float _rotationSpeed = 360f;
        [SerializeField, Range(0.1f, 1f)] private float _sizeRatio = 0.4f;
    }
}
