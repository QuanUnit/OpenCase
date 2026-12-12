using UnityEngine;

namespace Features.OthersDrop.Configs
{
    [CreateAssetMenu(menuName = "Configs/OthersDrop/" + nameof(OthersDropConfig), fileName = nameof(OthersDropConfig))]
    public class OthersDropConfig : ScriptableObject
    {
        public float MinCooldown => _minCooldown;
        public float MaxCooldown => _maxCooldown;
        public float MinDropPrice => _minDropPrice;
        public int MaxGenerationAttempts => _maxGenerationAttempts;

        [SerializeField, Min(0f)] private float _minCooldown = 0.5f;
        [SerializeField, Min(0f)] private float _maxCooldown = 2f;
        [SerializeField, Min(0f)] private float _minDropPrice = 10f;
        [SerializeField, Min(1)] private int _maxGenerationAttempts = 200;

        private void OnValidate()
        {
            _maxCooldown = Mathf.Max(_minCooldown, _maxCooldown);
        }
    }
}
