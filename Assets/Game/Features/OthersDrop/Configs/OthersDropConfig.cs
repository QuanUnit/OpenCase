using UnityEngine;

namespace Features.OthersDrop.Configs
{
    [CreateAssetMenu(menuName = "Configs/OthersDrop/" + nameof(OthersDropConfig), fileName = nameof(OthersDropConfig))]
    public class OthersDropConfig : ScriptableObject
    {
        public float MinCooldown => _minCooldown;
        public float MaxCooldown => _maxCooldown;

        [SerializeField, Min(0f)] private float _minCooldown = 0.5f;
        [SerializeField, Min(0f)] private float _maxCooldown = 2f;

        private void OnValidate()
        {
            _maxCooldown = Mathf.Max(_minCooldown, _maxCooldown);
        }
    }
}
